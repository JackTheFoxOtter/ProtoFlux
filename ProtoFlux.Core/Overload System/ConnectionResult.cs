using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public readonly struct InsertedCast
    {
        /// <summary>
        /// Instance of the cast node that was inserted
        /// </summary>
        public readonly ICast cast;

        /// <summary>
        /// Which node it was inserted for
        /// </summary>
        public readonly INode node;

        /// <summary>
        /// Which input of the node it was inserted for
        /// </summary>
        public readonly ElementRef input;

        public InsertedCast(ICast cast, INode node, ElementRef input)
        {
            this.cast = cast;
            this.node = node;
            this.input = input;
        }
    }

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
        public readonly List<InsertedCast> casts;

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

        public ConnectionResult(InsertedCast cast)
        {
            if (cast.cast != null)
                this.casts = new List<InsertedCast>() { cast };
            else
                this.casts = null;

            connected = true;
            overload = null;
            failReason = null;
        }

        public ConnectionResult(List<InsertedCast> casts)
        {
            this.casts = casts;

            connected = true;
            overload = null;
            failReason = null;
        }

        public ConnectionResult(NodeOverloadContext overload, List<InsertedCast> casts)
        {
            this.overload = overload;
            this.casts = casts;

            connected = true;

            failReason = null;
        }

        public ConnectionResult(NodeOverloadContext overload, InsertedCast cast = default)
        {
            this.overload = overload;

            if (cast.cast != null)
                this.casts = new List<InsertedCast>() { cast };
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

            List<InsertedCast> newCasts;

            if (casts != null && other.casts != null)
            {
                newCasts = new List<InsertedCast>(casts);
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
        public static ConnectionResult Cast(InsertedCast cast) => new ConnectionResult(cast);
        public static ConnectionResult Casts(List<InsertedCast> casts) => new ConnectionResult(casts);
        public static ConnectionResult Overload(NodeOverloadContext overload) => new ConnectionResult(overload, overload.InsertedCasts);

        public override string ToString() => $"Connected: {connected}. Casts: {casts?.Count ?? 0}. Overload: {overload}. FailReason: {failReason}";
    }
}
