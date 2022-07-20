using Spaghett.Core;
using Spaghett.Runtimes.DSP.Array;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

var rootGroup = new NodeGroup("Root");
var nestedGroup = new NodeGroup("Nested");
var superNestedGroup = new NodeGroup("SuperNested");

var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
var superNestedRuntime = superNestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();

var nestedImport = nestedRuntime.AddValueImport<int>();
var superImport = superNestedRuntime.AddValueImport<int>();

var nestedNest = nestedRuntime.AddNestedNode(superNestedRuntime);
var superNest = superNestedRuntime.AddNestedNode(nestedRuntime);

nestedNest.SetInputSource(0, nestedImport);
superNest.SetInputSource(0, superImport);

var nestedListener = nestedRuntime.AddNode<TestChangeListener>();
nestedListener.A.Source = nestedNest.Outputs.AddValueOutput<int>();

var nestedContinuous = nestedRuntime.AddNode<TestContinuousChange>();
//nestedListener.B.Source = nestedContinuous.Output;

nestedRuntime.AddExport(nestedListener.Output);
superNestedRuntime.AddExport(superNest.Outputs.AddValueOutput<int>());

var rootNest0 = rootRuntime.AddNestedNode(nestedRuntime);
var rootNest1 = rootRuntime.AddNestedNode(nestedRuntime);
var rootSuper0 = rootRuntime.AddNestedNode(superNestedRuntime);

var rootChange0 = rootRuntime.AddNode<TestChangeSource>();
var rootChange1 = rootRuntime.AddNode<TestChangeSource>();
var rootListener = rootRuntime.AddNode<TestChangeListener>();

rootNest0.SetInputSource(0, rootChange0.Output);
rootNest1.SetInputSource(0, rootChange1.Output);
rootSuper0.SetInputSource(0, rootNest1.GetOutput(0));

rootListener.A.Source = rootNest0.Outputs.GetValueOutput<int>(0);
rootListener.B.Source = rootSuper0.Outputs.GetValueOutput<int>(0);

rootGroup.RebuildChangeTrackingData();
Console.WriteLine(rootGroup.DebugChangeTrackingData());

var changedNodes = new HashSet<ElementPath<INode>>();
var changedOutput = new ElementPath<IOutput>(rootChange1.Output);
rootGroup.OutputChanged(changedOutput, changedNodes);

Console.WriteLine();

foreach (var node in changedNodes)
    Console.WriteLine(node);