using System;
using System.Collections.Generic;
using System.Linq;
using Fody;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

namespace Weavers
{
    public enum ElementType
    {
        NONE,
        Input,
        Output,
        Impulse,
        Action,
        InputList,
        OutputList,
        ImpulseList,
        ActionList,
    }

    public class ElementData
    {
        public FieldDefinition field;
        public ElementType type;
        public int index;
    }

    public class NodeWeaver : BaseModuleWeaver
    {
        void GetAllFields(TypeDefinition type, List<FieldDefinition> fields)
        {
            if (type.BaseType != null)
                GetAllFields(type.BaseType.Resolve(), fields);

            fields.AddRange(type.Fields);
        }

        public override void Execute()
        {
            foreach (var type in ModuleDefinition.Types)
            {
                if (!type.InheritsFrom("Spaghett.Core.Node"))
                    continue;

                WriteWarning($"Patching {type.Name}");

                var fields = new List<FieldDefinition>();
                var elementTypes = new List<ElementData>();

                GetAllFields(type, fields);

                // index fields
                foreach (var field in fields)
                {
                    var elementType = ClassifyElement(field);

                    if(elementType != ElementType.NONE)
                        elementTypes.Add(new ElementData()
                        {
                            field = field,
                            type = elementType
                        });
                }

                if (elementTypes.Count == 0)
                    continue;

                int singleInputCount = 0;
                int singleOutputCount = 0;

                foreach (var element in elementTypes)
                {
                    if (element.type == ElementType.Input)
                        element.index = singleInputCount++;

                    if (element.type == ElementType.Output)
                        element.index = singleOutputCount++;
                }

                // add constructor
                var defaultCtor = type.Methods.First(m => m.Name == ".ctor" && !m.HasParameters);
                var processor = defaultCtor.Body.GetILProcessor();

                // remove final Ret, it'll be re-added
                processor.RemoveAt(processor.Body.Instructions.Count - 1);

                int actionIndex = 0;
                int actionListIndex = 0;

                foreach(var element in elementTypes)
                {
                    var field = element.field;

                    if (RequiresInstantiation(field, element.type))
                    {
                        var fieldCtor = ModuleDefinition.ImportReference(field.FieldType.Resolve().GetConstructors().First());
                        fieldCtor = fieldCtor.MakeHostInstanceGeneric(field.FieldType);

                        processor.Emit(OpCodes.Ldarg_0);

                        if (fieldCtor.HasParameters)
                        {
                            processor.Emit(OpCodes.Ldarg_0);

                            if (element.type == ElementType.Action)
                                processor.Emit(OpCodes.Ldc_I4, actionIndex++);
                            else if (element.type == ElementType.ActionList)
                                processor.Emit(OpCodes.Ldc_I4, actionListIndex++);
                        }

                        processor.Emit(OpCodes.Newobj, fieldCtor);
                        processor.Emit(OpCodes.Stfld, field);
                    }
                }

                processor.Emit(OpCodes.Ret);

                foreach (var method in type.Methods)
                {
                    if (!method.HasBody)
                        continue;

                    WriteWarning($"\tMethod: {method.Name}");

                    var il = method.Body.GetILProcessor();

                    // start from instruction 2, because it will always need at least 2 instructions prior
                    for(int i = 2; i < il.Body.Instructions.Count; i++)
                    {
                        var op = il.Body.Instructions[i];

                        if (op.OpCode == OpCodes.Call && op.Operand is GenericInstanceMethod targetMethod
                            && IsIndexReplacementMethod(targetMethod))
                        {
                            var op2 = il.Body.Instructions[i - 2];

                            WriteWarning("\t\tPatching: " + targetMethod.Name
                                + " - " + op2.OpCode);

                            // Single field
                            if (op2.OpCode == OpCodes.Ldfld)
                            {
                                // Patch the ReadValue call
                                var field = (FieldReference)op2.Operand;

                                var data = elementTypes.First(d => d.field.Name == field.Name);

                                // Replace the argument with the actual index
                                il.Replace(i - 2, Instruction.Create(OpCodes.Ldc_I4, data.index));

                                var extensions = targetMethod.DeclaringType.Resolve();
                                var replacementMethod = ModuleDefinition.ImportReference(extensions.Methods.First(m => m.Name == targetMethod.Name &&
                                    m.Parameters.Count > 0 && m.Parameters[0].ParameterType.Name.Contains("Int")));

                                var generic = new GenericInstanceMethod(replacementMethod);
                                generic.GenericArguments.Add(targetMethod.GenericArguments[0]);

                                op.Operand = generic;

                                // remove loading of "this" that's needed for loading the field
                                RemoveInstructionAndUpdateJumps(il, i - 3);

                                // don't forget to adjust the index appropriatelly, since all the instructions have shifted
                                i--;
                            }
                            else if(IsInputList(targetMethod))
                            {
                                var op3 = il.Body.Instructions[i - 3];

                                var field = (FieldReference)op3.Operand;
                                var data = elementTypes.First(d => d.field.Name == field.Name);

                                // Insert instructions to compute the total offset
                                il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Ldc_I4, singleInputCount));

                                for (int n = 0; n < elementTypes.Count; n++)
                                {
                                    var elementData = elementTypes[n];

                                    if(elementData.type == ElementType.InputList)
                                    {
                                        if (elementData.field.Name == field.Name)
                                            break;

                                        // Must add the number of elements dynamically
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Ldarg_0));
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Ldfld, elementData.field));
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Callvirt, 
                                            ModuleDefinition.ImportReference(elementData.field.FieldType.Resolve().Methods.First(m => m.Name == "get_Count"))));
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Add));
                                    }
                                }

                                // remap the method to the one with offset
                                var extensions = targetMethod.DeclaringType.Resolve();

                                var replacementMethod = ModuleDefinition.ImportReference(extensions.Methods.First(m => m.Name == targetMethod.Name &&
                                    m.Parameters.Count > targetMethod.Parameters.Count &&
                                    TypesMatch(m.Parameters[0].ParameterType, targetMethod.Parameters[0].ParameterType)));

                                var generic = new GenericInstanceMethod(replacementMethod);
                                generic.GenericArguments.Add(targetMethod.GenericArguments[0]);

                                op.Operand = generic;
                            }
                        }
                    }
                }
            }
        }

        static void RemoveInstructionAndUpdateJumps(ILProcessor il, int index)
        {
            var instruction = il.Body.Instructions[index];
            var next = il.Body.Instructions[index + 1];

            for(int i = 0; i < il.Body.Instructions.Count; i++)
            {
                var op = il.Body.Instructions[i];

                if (op.Operand == instruction)
                    op.Operand = next;
            }

            il.RemoveAt(index);
        }

        bool TypesMatch(TypeReference a, TypeReference b)
        {
            return a.Name == b.Name;
        }

        bool RequiresInstantiation(FieldDefinition field, ElementType elementType)
        {
            // must be readonly
            if (!field.IsInitOnly)
                return false;

            switch(elementType)
            {
                case ElementType.Output:
                case ElementType.InputList:
                case ElementType.OutputList:
                case ElementType.ImpulseList:
                case ElementType.ActionList:
                case ElementType.Action:
                    return true;

                default:
                    return false;
            }
        }

        bool IsIndexReplacementMethod(GenericInstanceMethod method)
        {
            if (method.Parameters.Count == 0)
                return false;

            var paramType = method.Parameters[0].ParameterType.Name;

            WriteWarning($"\t\tCheck Index: {method.Name} - {paramType}");

            if (!paramType.Contains("ValueInput") &&
                !paramType.Contains("ValueOutput") &&
                !paramType.Contains("ObjectInput") &&
                !paramType.Contains("ObjectOutput") &&
                !paramType.Contains("IInputList"))
                return false;

            if (method.Name.Contains("ReadValue"))
                return true;

            if (method.Name.Contains("GetInputBuffer"))
                return true;

            if (method.Name.Contains("GetOutputBuffer"))
                return true;

            if (method.Name.Contains("Collect"))
                return true;

            return false;
        }

        bool IsInputList(GenericInstanceMethod method)
        {
            var name = method.Parameters[0].ParameterType.Name;

            WriteWarning($"\t\tChecking IsInputList: {method.Name} - {name}");

            if (name.Contains("IInputList"))
                return true;

            if (name.Contains("ValueInputList"))
                return true;

            if (name.Contains("ObjectInputList"))
                return true;

            return false;
        }

        ElementType ClassifyElement(FieldDefinition field)
        {
            var typename = field.FieldType.Name;

            if (typename.Contains("InputList"))
                return ElementType.InputList;

            if (typename.Contains("ValueInputList"))
                return ElementType.InputList;

            if (typename.Contains("ObjectInputList"))
                return ElementType.InputList;

            if (typename.Contains("OutputList"))
                return ElementType.OutputList;

            if (typename.Contains("ValueOutputList"))
                return ElementType.OutputList;

            if (typename.Contains("ObjectOutputList"))
                return ElementType.OutputList;

            if (typename.Contains("ImpulseList"))
                return ElementType.ImpulseList;

            if (typename.Contains("ActionList"))
                return ElementType.ActionList;

            if (typename.Contains("ValueInput"))
                return ElementType.Input;

            if (typename.Contains("ObjectInput"))
                return ElementType.Input;

            if (typename.Contains("ValueOutput"))
                return ElementType.Output;

            if (typename.Contains("ObjectOutput"))
                return ElementType.Output;

            if (typename.Contains("Impulse"))
                return ElementType.Impulse;

            if (typename.Contains("Action"))
                return ElementType.Action;

            return ElementType.NONE;
        }

        public override IEnumerable<string> GetAssembliesForScanning()
        {
            yield return "netstandard";
            yield return "mscorlib";
        }

        public override bool ShouldCleanReference => true;
    }
}
