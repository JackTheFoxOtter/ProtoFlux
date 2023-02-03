using Spaghett.Core.TestNodes;
using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

var sequence = new List<int>();

var group = new NodeGroup("Group");
var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

var step0 = runtime.AddNode<TestAsyncImpulseNode>();
var step1 = runtime.AddNode<TestAsyncImpulseNode>();
var step2 = runtime.AddNode<TestAsyncImpulseNode>();

step0.OnTriggered += async () => { sequence.Add(0); Console.WriteLine("Step 0"); await Task.Delay(500); };
step1.OnTriggered += async () => { sequence.Add(1); Console.WriteLine("Step 1"); await Task.Delay(500); };
step2.OnTriggered += async () => { sequence.Add(2); Console.WriteLine("Step 2"); await Task.Delay(500); };

step0.Next.Target = step1;
step1.Next.Target = step2;

runtime.AddImpulseImport(step0, true);

runtime.Rebuild();

var context = new ExecutionContext();

runtime.BeginStackFrame(context);
await runtime.ExecuteAsyncImpulseImport(0, context);
runtime.EndStackFrame(context);

Console.WriteLine("DONE");