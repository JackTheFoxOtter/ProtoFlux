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
        Operation,
        GlobalRef,
        InputList,
        OutputList,
        ImpulseList,
        OperationList,
        GlobalRefList,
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
            WeaveNodes();
        }

        void WeaveNodes()
        {
            foreach (var type in ModuleDefinition.Types)
            {
                if (!type.InheritsFrom("ProtoFlux.Core.Node"))
                    continue;

                try
                {
                    WeaveNode(type);
                }
                catch(Exception ex)
                {
                    WriteError($"Exception weaving node {type.Name}\n{ex}");
                }
            }
        }

        void WeaveNode(TypeDefinition type)
        {
            WriteWarning($"Patching {type.Name}");

            var fields = new List<FieldDefinition>();
            var elementTypes = new List<ElementData>();

            GetAllFields(type, fields);

            // index fields
            foreach (var field in fields)
            {
                var elementType = ClassifyElement(field);

                if (elementType != ElementType.NONE)
                    elementTypes.Add(new ElementData()
                    {
                        field = field,
                        type = elementType
                    });
            }

            if (elementTypes.Count == 0)
                return;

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
            var defaultCtor = type.Methods.FirstOrDefault(m => m.Name == ".ctor" && !m.HasParameters);

            if (defaultCtor == null)
                throw new Exception($"Node {type} has no default constructor");

            var processor = defaultCtor.Body.GetILProcessor();

            // remove final Ret, it'll be re-added
            processor.RemoveAt(processor.Body.Instructions.Count - 1);

            int operationIndex = 0;
            int operationListIndex = 0;
            int globalRefIndex = 0;
            int globalRefListIndex = 0;

            foreach (var element in elementTypes)
            {
                var field = element.field;

                // Do not generate constructors for fields that belong to the parent classes - it's their responsibility
                if (field.DeclaringType != type)
                    continue;

                if (RequiresInstantiation(field, element.type))
                {
                    var fieldCtor = ModuleDefinition.ImportReference(field.FieldType.Resolve().GetConstructors().FirstOrDefault());

                    if (fieldCtor == null)
                        throw new Exception($"Element: {element} of type {field.FieldType} on node {type} has no default constructor!");

                    fieldCtor = fieldCtor.MakeHostInstanceGeneric(field.FieldType);

                    processor.Emit(OpCodes.Ldarg_0);

                    if (fieldCtor.HasParameters)
                    {
                        processor.Emit(OpCodes.Ldarg_0);

                        if (element.type == ElementType.Operation)
                            processor.Emit(OpCodes.Ldc_I4, operationIndex++);
                        else if (element.type == ElementType.OperationList)
                            processor.Emit(OpCodes.Ldc_I4, operationListIndex++);
                        else if (element.type == ElementType.GlobalRef)
                            processor.Emit(OpCodes.Ldc_I4, globalRefIndex++);
                        else if (element.type == ElementType.GlobalRefList)
                            processor.Emit(OpCodes.Ldc_I4, globalRefListIndex++);
                    }

                    processor.Emit(OpCodes.Newobj, fieldCtor);
                    processor.Emit(OpCodes.Stfld, field);
                }
            }

            processor.Emit(OpCodes.Ret);

            var methods = new List<MethodDefinition>();

            foreach (var method in type.Methods)
                methods.Add(method);

            foreach (var nestedType in type.NestedTypes)
                foreach (var method in nestedType.Methods)
                    methods.Add(method);

            foreach (var method in methods)
            {
                if (!method.HasBody)
                    continue;

                var il = method.Body.GetILProcessor();

                // start from instruction 2, because it will always need at least 2 instructions prior
                for (int i = 2; i < il.Body.Instructions.Count; i++)
                {
                    var op = il.Body.Instructions[i];

                    if (op.OpCode == OpCodes.Call && op.Operand is GenericInstanceMethod targetMethod)
                    {
                        if (IsIndexReplacementMethod(targetMethod))
                        {
                            var op2 = il.Body.Instructions[i - 2];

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
                            else if (IsInputList(targetMethod))
                            {
                                var data = FindFieldForCall(il, i, elementTypes);

                                // Insert instructions to compute the total offset
                                il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Ldc_I4, singleInputCount));

                                for (int n = 0; n < elementTypes.Count; n++)
                                {
                                    var elementData = elementTypes[n];

                                    if (elementData.type == ElementType.InputList)
                                    {
                                        if (elementData.field.Name == data.field.Name)
                                            break;

                                        // Must add the number of elements dynamically
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Ldarg_0));
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Ldfld, elementData.field));
                                        il.Body.Instructions.Insert(i++, Instruction.Create(OpCodes.Callvirt,
                                            ModuleDefinition.ImportReference(FindMethodInHierarchy(elementData.field.FieldType.Resolve(), m => m.Name == "get_Count"))));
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
                        else if (IsDefaultValueReplacementMethod(targetMethod))
                        {
                            ElementData data = FindFieldForCall(il, i, elementTypes);

                            if (data != null)
                            {
                                var expectedType = targetMethod.GenericArguments[0];

                                var defaultValue = data.field.CustomAttributes.FirstOrDefault(a => a.AttributeType.Name.StartsWith("DefaultValue"));

                                if (defaultValue != null)
                                {
                                    var arg = (CustomAttributeArgument)defaultValue.ConstructorArguments[0].Value;

                                    // Make sure it actually matches the parameter type
                                    if (arg.Type.Name == expectedType.Name)
                                    {
                                        // Replace the load of the default value with the one fetched from the attribute
                                        il.Body.Instructions[i - 1] = CreateValueInstruction(arg);
                                    }
                                    else
                                    {
                                        WriteWarning($"DefaultValue type mismatch on {method.Name} on {type.Name}. " +
                                            $"Expected: {expectedType}. Attribute: {arg.Type}");
                                    }
                                }
                                else
                                {
                                    var referenceName = data.field.Name + "Default";

                                    // check if there is default value property
                                    var property = FindProperty(type, p =>
                                        p.Name == referenceName &&
                                        p.PropertyType.Name == expectedType.Name &&
                                        p.GetMethod != null &&
                                        !p.HasThis);

                                    if (property != null)
                                    {
                                        WriteWarning($"FOUND default property: {referenceName} for {type.Name}. Instruction: {il.Body.Instructions[i - 2].OpCode}");

                                        if (il.Body.Instructions[i - 2].OpCode == OpCodes.Initobj)
                                        {
                                            // this is initializing a default value, which are three instructions:
                                            // ldloca
                                            // initobj
                                            // ldloc

                                            RemoveInstructionAndUpdateJumps(il, (i--) - 1);
                                            RemoveInstructionAndUpdateJumps(il, (i--) - 1);
                                            il.Body.Instructions[i - 1] = Instruction.Create(OpCodes.Call, property.GetMethod);
                                        }
                                        else if (il.Body.Instructions[i - 1].OpCode.ToString().ToLower().StartsWith("ldc"))
                                        {
                                            // this is simply loading default value on the stack as a primitive value
                                            il.Body.Instructions[i - 1] = Instruction.Create(OpCodes.Call, property.GetMethod);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        PropertyDefinition FindProperty(TypeDefinition type, Func<PropertyDefinition, bool> filter)
        {
            var property = type.Properties.FirstOrDefault(filter);

            if (property != null)
                return property;

            if (type.BaseType != null)
                return FindProperty(type.BaseType.Resolve(), filter);

            return null;
        }

        Instruction CreateValueInstruction(CustomAttributeArgument arg)
        {
            if(arg.Value is bool boolean)
                return Instruction.Create(boolean ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);

            if (arg.Value is sbyte sb)
                return Instruction.Create(OpCodes.Ldc_I4, sb);

            if (arg.Value is short s)
                return Instruction.Create(OpCodes.Ldc_I4, s);

            if (arg.Value is int i)
                return Instruction.Create(OpCodes.Ldc_I4, i);

            if (arg.Value is long l)
                return Instruction.Create(OpCodes.Ldc_I8, l);


            if (arg.Value is byte b)
                return Instruction.Create(OpCodes.Ldc_I4, b);

            if (arg.Value is ushort us)
                return Instruction.Create(OpCodes.Ldc_I4, us);

            if (arg.Value is uint ui)
                return Instruction.Create(OpCodes.Ldc_I4, ui);

            if (arg.Value is ulong ul)
                return Instruction.Create(OpCodes.Ldc_I8, ul);


            if (arg.Value is float f)
                return Instruction.Create(OpCodes.Ldc_R4, f);

            if (arg.Value is double d)
                return Instruction.Create(OpCodes.Ldc_R8, d);

            if (arg.Value is string str)
                return Instruction.Create(OpCodes.Ldstr, str);

            throw new NotImplementedException($"Missing support for argument of type {arg.Value?.GetType()}");
        }

        static MethodDefinition FindMethodInHierarchy(TypeDefinition type, Func<MethodDefinition, bool> filter)
        {
            var method = type.Methods.FirstOrDefault(filter);

            if (method != null)
                return method;

            if (type.BaseType != null)
                return FindMethodInHierarchy(type.BaseType.Resolve(), filter);

            return null;
        }

        static ElementData FindFieldForCall(ILProcessor il, int callIndex, List<ElementData> elementTypes)
        {
            // find the field for a call to a method
            // TODO!!! Replace this with more robust method that actually tracks the stack?
            // There could be a number of dynamic things happening to determine which field to load
            // That might need handling in the future

            for (int n = callIndex - 1; n >= 0; n--)
            {
                var _op = il.Body.Instructions[n];

                if (_op.OpCode != OpCodes.Ldfld)
                    continue;

                var field = (FieldReference)_op.Operand;
                var data = elementTypes.FirstOrDefault(d => d.field.Name == field.Name);

                if (data != null)
                    return data;
            }

            return null;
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

        static bool TypesMatch(TypeReference a, TypeReference b) => a.Name == b.Name;

        static bool RequiresInstantiation(FieldDefinition field, ElementType elementType)
        {
            switch(elementType)
            {
                case ElementType.Output:
                case ElementType.InputList:
                case ElementType.OutputList:
                case ElementType.ImpulseList:
                case ElementType.OperationList:
                case ElementType.Operation:
                case ElementType.GlobalRef:
                case ElementType.GlobalRefList:
                    // must be readonly
                    if (!field.IsInitOnly)
                        throw new Exception($"Field {field.Name} on {field.DeclaringType.Name} must be marked as readonly");

                    return true;

                default:
                    return false;
            }
        }

        static bool IsIndexReplacementMethod(GenericInstanceMethod method)
        {
            if (method.Parameters.Count == 0)
                return false;

            var paramType = method.Parameters[0].ParameterType.Name;

            if (!paramType.Contains("ValueInput") &&
                !paramType.Contains("ValueArgument") &&
                !paramType.Contains("ValueOutput") &&
                !paramType.Contains("ObjectInput") &&
                !paramType.Contains("ObjectArgument") &&
                !paramType.Contains("ObjectOutput") &&
                !paramType.Contains("IInputList"))
                return false;

            if (method.Name.Contains("ReadValue") ||
                method.Name.Contains("ReadObject"))
                return true;

            if (method.Name.Contains("GetInputBuffer"))
                return true;

            if (method.Name.Contains("GetOutputBuffer"))
                return true;

            if (method.Name.Contains("Collect"))
                return true;

            return false;
        }

        static bool IsDefaultValueReplacementMethod(GenericInstanceMethod method)
        {
            if (method.Parameters.Count == 0)
                return false;

            var paramType = method.Parameters[0].ParameterType.Name;

            if (!paramType.Contains("ValueInput") &&
                !paramType.Contains("ObjectInput") &&
                !paramType.Contains("ValueArgument") &&
                !paramType.Contains("ObjectArgument"))
                return false;

            if (method.Name == "Evaluate")
                return true;

            return false;
        }

        static bool IsInputList(GenericInstanceMethod method)
        {
            var name = method.Parameters[0].ParameterType.Name;

            if (name.Contains("IInputList"))
                return true;

            if (name.Contains("ValueInputList") || name.Contains("ValueArgumentList"))
                return true;

            if (name.Contains("ObjectInputList") || name.Contains("ObjectArgumentList"))
                return true;

            return false;
        }

        static ElementType ClassifyElement(FieldDefinition field)
        {
            var typename = field.FieldType.Name;

            // Make sure it's in the right namespace
            if (!field.FieldType.FullName.Contains("ProtoFlux"))
                return ElementType.NONE;

            if (typename.Contains("InputList") || typename.Contains("ArgumentList"))
                return ElementType.InputList;

            if (typename.Contains("ValueInputList") || typename.Contains("ValueArgumentList"))
                return ElementType.InputList;

            if (typename.Contains("ObjectInputList") || typename.Contains("ObjectArgumentList"))
                return ElementType.InputList;

            if (typename.Contains("OutputList"))
                return ElementType.OutputList;

            if (typename.Contains("ValueOutputList"))
                return ElementType.OutputList;

            if (typename.Contains("ObjectOutputList"))
                return ElementType.OutputList;

            if (typename.Contains("CallList") || typename.Contains("ContinuationList"))
                return ElementType.ImpulseList;

            if (typename.Contains("OperationList"))
                return ElementType.OperationList;

            if (typename.StartsWith("GlobalRefList"))
                return ElementType.GlobalRefList;

            if (typename.Contains("ValueInput") || typename.Contains("ValueArgument"))
                return ElementType.Input;

            if (typename.Contains("ObjectInput") || typename.Contains("ObjectArgument"))
                return ElementType.Input;

            if (typename.Contains("ValueOutput"))
                return ElementType.Output;

            if (typename.Contains("ObjectOutput"))
                return ElementType.Output;

            if (typename.Contains("Impulse"))
                return ElementType.Impulse;

            if (typename.Contains("Operation"))
                return ElementType.Operation;

            if (typename.StartsWith("GlobalRef"))
                return ElementType.GlobalRef;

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
