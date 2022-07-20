using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Rocks;

namespace Weavers
{
    public static class CecilExtensions
    {
        public static MethodReference MakeGeneric(this MethodReference method, params TypeReference[] args)
        {
            if (args.Length == 0)
                return method;

            if (method.GenericParameters.Count != args.Length)
                throw new ArgumentException("Invalid number of generic type arguments supplied");


            var genericTypeRef = new GenericInstanceMethod(method);

            foreach (var arg in args)
                genericTypeRef.GenericArguments.Add(arg);

            return genericTypeRef;
        }

        static TypeReference ReplaceGenericParameter(TypeReference type, GenericParameter generic)
        {
            if (type.IsGenericParameter)
                return generic;

            return type;
        }

        public static MethodReference MakeHostInstanceGeneric(this MethodReference self, TypeReference genericType)
        {
            var reference = new MethodReference(self.Name, self.ReturnType, genericType)
            {
                HasThis = self.HasThis,
                ExplicitThis = self.ExplicitThis,
                CallingConvention = self.CallingConvention
            };

            foreach (var parameter in self.Parameters)
                reference.Parameters.Add(new ParameterDefinition(parameter.ParameterType));

            foreach (var generic_parameter in self.GenericParameters)
                reference.GenericParameters.Add(new GenericParameter(generic_parameter.Name, reference));

            return reference;
        }

        public static bool InheritsFrom(this TypeDefinition type, string baseTypeName, bool includeSelf = false, bool partialMatch = false)
        {
            if (includeSelf)
            {
                if (partialMatch)
                {
                    if (type.FullName.StartsWith(baseTypeName))
                        return true;
                }
                else if (type.FullName == baseTypeName)
                    return true;
            }

            if (type.BaseType == null)
                return false;

            if (partialMatch)
            {
                if (type.BaseType.FullName.StartsWith(baseTypeName))
                    return true;
            }
            else
            {
                if (type.BaseType.FullName == baseTypeName)
                    return true;
            }

            return type.BaseType.Resolve().InheritsFrom(baseTypeName, false, partialMatch);
        }

        public static bool HasInterface(this TypeDefinition type, string interfaceTypeName)
        {
            return type.EnumerateAllInterfaces().Any(i => i.FullName == interfaceTypeName);
        }

        public static IEnumerable<FieldDefinition> EnumerateFieldsUpToBase(this TypeDefinition type, string baseTypeName)
        {
            foreach (var field in type.Fields)
                yield return field;

            if (type.FullName != baseTypeName)
            {
                foreach (var field in type.BaseType.Resolve().EnumerateFieldsUpToBase(baseTypeName))
                    yield return field;
            }
        }

        public static IEnumerable<TypeReference> EnumerateAllInterfaces(this TypeDefinition type)
        {
            foreach (var @interface in type.Interfaces)
                yield return @interface.InterfaceType;

            if (type.BaseType != null)
            {
                foreach (var @interface in type.BaseType.Resolve().EnumerateAllInterfaces())
                    yield return @interface;
            }
        }

        public static IEnumerable<MethodDefinition> EnumerateAllMethods(this TypeDefinition type)
        {
            foreach (var method in type.Methods)
                yield return method;

            if (type.BaseType != null)
            {
                foreach (var method in type.BaseType.Resolve().EnumerateAllMethods())
                    yield return method;
            }
        }

        public static FieldReference GetGenericFieldReference(this FieldDefinition field, TypeReference onType = null)
        {
            if (!field.DeclaringType.HasGenericParameters)
                return field;

            var declaringType = new GenericInstanceType(field.DeclaringType);
            foreach (var p in field.DeclaringType.GenericParameters)
                declaringType.GenericArguments.Add(p);

            return new FieldReference(field.Name, field.FieldType, onType ?? declaringType);
        }

        public static FieldReference GetGenericFieldReference(this FieldDefinition field, TypeReference onType, ModuleDefinition module)
        {
            var genericFieldType = field.FieldType as GenericInstanceType;

            if (genericFieldType == null)
                return module.ImportReference(field, onType);

            //var declaringType = new GenericInstanceType(module.ImportReference(field.DeclaringType, onType));

            //foreach (var p in field.DeclaringType.GenericParameters)
            //    declaringType.GenericArguments.Add(module.ImportReference(p, onType));

            var onTypeInstance = onType as GenericInstanceType;

            var fieldDef = module.ImportReference(field.FieldType, onType).Resolve();

            var genArguments = new TypeReference[genericFieldType.GenericArguments.Count];

            for (int i = 0; i < genArguments.Length; i++)
            {
                TypeReference genArg = genericFieldType.GenericArguments[i];

                if (onTypeInstance != null)
                {
                    for (int j = 0; j < field.DeclaringType.GenericParameters.Count; j++)
                    {
                        if (genArg.FullName == field.DeclaringType.GenericParameters[j].FullName)
                            genArg = onTypeInstance.GenericArguments[j];
                    }
                }

                genArguments[i] = genArg;
            }

            var fieldRef = module.ImportReference(fieldDef.MakeGenericInstanceType(genArguments), onType);

            return module.ImportReference(new FieldReference(field.Name, fieldRef, onType), onType);
        }

        public static MethodReference GetConstructor(TypeReference type, ModuleDefinition module, out bool isMethodCall)
        {
            try
            {
                if (type.IsGenericParameter)
                {
                    var activator = module.ImportReference(typeof(Activator)).Resolve();

                    var method = activator.Methods.First(m => m.Name == "CreateInstance" && m.HasGenericParameters && !m.HasParameters);

                    var methodRef = method.MakeGeneric(type);
                    //methodRef = module.ImportReference(methodRef, (GenericParameter)type);

                    isMethodCall = true;

                    return methodRef;
                }
                else if (type.IsGenericInstance)
                {
                    var genType = (GenericInstanceType)type;

                    var ctorDef = genType.Resolve().GetConstructors().First(ctr => !ctr.HasParameters && !ctr.IsStatic);
                    var ctorRef = ctorDef.MakeHostInstanceGeneric(genType);
                    ctorRef = module.ImportReference(ctorRef);

                    isMethodCall = false;

                    return ctorRef;
                }
                else
                {
                    var typeDef = type.Resolve();
                    var ctorDef = typeDef.GetConstructors().First(ctr => !ctr.HasParameters && !ctr.IsStatic);
                    var ctorRef = module.ImportReference(ctorDef);

                    isMethodCall = false;

                    return ctorRef;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception getting constructor for type: {type.FullName}");
                throw ex;
            }
        }
    }
}
