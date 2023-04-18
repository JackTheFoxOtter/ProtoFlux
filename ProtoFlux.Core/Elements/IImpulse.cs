using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public enum ImpulseType
    {
        Continuation,
        Call,
        AsyncCall,
        SyncResumption,
        AsyncResumption,
    }

    public interface IImpulse
    {
        IOperation Target { get; set; }
        ImpulseType ImpulseType { get; }
    }

    public interface ICall : IImpulse
    {
        new ISyncOperation Target { get; set; }
    }

    public interface IAsyncCall : IImpulse
    {

    }

    public interface IContinuation : IImpulse
    {

    }

    public interface IResumption : IImpulse
    {

    }

    public interface ISyncResumption : IResumption
    {
        new ISyncOperation Target { get; set; }
    }

    public interface IAsyncResumption : IResumption
    {
        
    }
}
