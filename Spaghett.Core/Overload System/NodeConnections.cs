using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public readonly struct InputType
    {
        public readonly Type type;
        public readonly NodeRuntime runtime;

        public InputType(Type type, NodeRuntime runtime)
        {
            this.type = type;
            this.runtime = runtime;
        }
    }

    public class NodeConnections
    {
        public Dictionary<string, InputType> fixedInputs = new Dictionary<string, InputType>();
        public Dictionary<string, List<InputType>> listInputs = new Dictionary<string, List<InputType>>();
        public Dictionary<string, InputType> fixedReferences = new Dictionary<string, InputType>();

        public bool SetInput(ElementRef input, string name, Type type, NodeRuntime runtime)
        {
            if (input.IsDynamic)
                return SetListInput(name, input.index, type, runtime);
            else
                return SetInput(name, type, runtime);
        }

        public bool SetInput(string name, Type type, NodeRuntime runtime)
        {
            if (fixedInputs.TryGetValue(name, out var existingType) && 
                existingType.type == type && existingType.runtime == runtime)
                return false;

            fixedInputs[name] = new InputType(type, runtime);

            return true;
        }

        public bool SetReference(string name, Type type, NodeRuntime runtime)
        {
            if (fixedReferences.TryGetValue(name, out var existingType) && 
                existingType.type == type && existingType.runtime == runtime)
                return false;

            fixedReferences[name] = new InputType(type, runtime);

            return true;
        }

        public bool SetListInput(string name, int index, Type type, NodeRuntime runtime)
        {
            if(!listInputs.TryGetValue(name, out var typeList))
            {
                typeList = new List<InputType>();
                listInputs.Add(name, typeList);
            }

            if (index < 0)
                index = typeList.Count;

            while (typeList.Count <= index)
                typeList.Add(default);

            if(typeList[index].type == type && typeList[index].runtime == runtime)
                return false;

            typeList[index] = new InputType(type, runtime);

            return true;
        }

        public static NodeConnections GetFromNode(INode node)
        {
            var connections = new NodeConnections();

            for(int i = 0; i < node.FixedInputCount; i++)
            {
                var source = node.GetInputSource(i);
                var type = GetActualConnectedType(source);

                if (type == null)
                    continue;

                connections.fixedInputs.Add(node.GetInputName(i), new InputType(type, source.OwnerNode.Runtime));
            }

            for(int i = 0; i < node.DynamicInputCount; i++)
            {
                var type = node.GetInputListTypeConstraint(i);

                // it's variable input list, don't care about output
                if (type == null)
                    continue;

                var typeList = new List<InputType>();
                var list = node.GetInputList(i);

                for (int j = 0; j < list.Count; j++)
                {
                    var source = list.GetInputSource(j);
                    typeList.Add(new InputType(GetActualConnectedType(source), source.OwnerNode.Runtime));
                }

                connections.listInputs.Add(node.GetInputListName(i), typeList);
            }

            for(int i = 0; i < node.FixedReferenceCount; i++)
            {
                var target = node.GetReferenceTarget(i);

                if (target != null)
                    connections.fixedReferences.Add(node.GetReferenceName(i), new InputType(target.GetType(), target.Runtime));
            }

            return connections;
        }

        public static Type GetActualConnectedType(IOutput source)
        {
            for(; ; )
            {
                // nothing is connected
                if (source == null)
                    return null;

                if (source.OwnerNode is DataImportNode)
                    return source.OutputType;

                // not a passthrough node, can just return the type
                if (!source.OwnerNode.IsPassthrough)
                    return source.OutputType;

                // pass through the node
                source = source.OwnerNode.GetInputSource(0);
            }
        }
    }
}
