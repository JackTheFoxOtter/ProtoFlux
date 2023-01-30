using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    public delegate void ExecutionOperationHandler<in C>(C context) where C : ExecutionContext;
    public delegate void ExecutionListOperationHandler<in C>(C context, int index) where C : ExecutionContext;
    public delegate void ExecutionImpulseExportHandler(ExecutionContext context, int index);
}
