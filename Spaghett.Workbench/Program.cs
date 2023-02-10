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

var binding = node.GetGlobalRefBinding(0);

runtime.RemoveNode(node);

runtime.Rebuild();

var context = new ExecutionContext();

runtime.BeginStackFrame(context);
await runtime.ExecuteAsyncImpulseImport(0, context);
runtime.EndStackFrame(context);

Console.WriteLine("DONE");