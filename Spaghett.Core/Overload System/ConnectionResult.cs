using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public readonly struct ConnectionResult
    {
        /// <summary>
        /// Indicates if the connection succeeded
        /// </summary>
        public readonly bool connected;

        /// <summary>
        /// Reason (if any) on why the connection has failed
        /// </summary>
        public readonly string failReason;

        /// <summary>
        /// If a new cast nodes were inserted, they'll be referenced here
        /// </summary>
        public readonly List<ICast> casts;

        /// <summary>
        /// If the node was overloaded for the connection, this will hold the information about the
        /// overloaded types
        /// </summary>
        public readonly NodeOverloadContext overload;

        public ConnectionResult(bool connected, string failReason = null)
        {
            this.connected = connected;

            casts = null;
            overload = null;
            this.failReason = failReason;
        }

        public ConnectionResult(ICast cast)
        {
            if (cast != null)
                this.casts = new List<ICast>() { cast };
            else
                this.casts = null;

            connected = true;
            overload = null;
            failReason = null;
        }

        public ConnectionResult(List<ICast> casts)
        {
            this.casts = casts;

            connected = true;
            overload = null;
            failReason = null;
        }

        public ConnectionResult(NodeOverloadContext overload, List<ICast> casts)
        {
            this.overload = overload;
            this.casts = casts;

            connected = true;

            failReason = null;
        }

        public ConnectionResult(NodeOverloadContext overload, ICast cast = null)
        {
            this.overload = overload;

            if (cast != null)
                this.casts = new List<ICast>() { cast };
            else
                this.casts = null;

            connected = true;

            failReason = null;
        }

        public ConnectionResult Combine(ConnectionResult other)
        {
            if (connected != other.connected)
                throw new InvalidOperationException("Cannot combine connection result where one failed and other didn't.\n" +
                    $"First Result: {this}\nSecond Result: {this}");

            if (overload != null && other.overload != null && overload != other.overload)
                throw new InvalidOperationException("Cannot combine two connection results with different overload contexts");

            List<ICast> newCasts;

            if (casts != null && other.casts != null)
            {
                newCasts = new List<ICast>(casts);
                newCasts.AddRange(other.casts);
            }
            else
                newCasts = casts ?? other.casts;

            if (!connected)
                return this;

            return new ConnectionResult(overload ?? other.overload, newCasts);
        }

        public static ConnectionResult Failed(string reason) => new ConnectionResult(false, reason);
        public static ConnectionResult Success => new ConnectionResult(true);
        public static ConnectionResult Cast(ICast cast) => new ConnectionResult(cast);
        public static ConnectionResult Casts(List<ICast> casts) => new ConnectionResult(casts);
        public static ConnectionResult Overload(NodeOverloadContext overload) => new ConnectionResult(overload, overload.InsertedCasts);

        public override string ToString() => $"Connected: {connected}. Casts: {casts?.Count ?? 0}. Overload: {overload}. FailReason: {failReason}";
    }
}
