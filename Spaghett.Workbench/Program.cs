using Spaghett.Core.TestNodes;
using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Runtimes.Execution.Nodes;

var group = new NodeGroup("Group");
var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

var global = runtime.AddGlobal<object>("Test");

var node = runtime.AddNode<GlobalToObjectOutput<object>>();

node.Global.Global = global;

var execMetadata = node.ExecutionMetadata;

var binding = node.GetGlobalRefBinding(0);

runtime.RemoveNode(node);

runtime.Rebuild();

var context = new ExecutionContext();

node.GlobalChanged<object>(0, 4, 8, context);

runtime.BeginStackFrame(context);
runtime.EndStackFrame(context);

Console.WriteLine("DONE");