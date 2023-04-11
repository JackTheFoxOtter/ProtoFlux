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
        /// If a new cast node was inserted, it'll be referenced here
        /// </summary>
        public readonly ICast cast;

        /// <summary>
        /// If the node was overloaded for the connection, this will hold the information about the
        /// overloaded types
        /// </summary>
        public readonly NodeOverloadContext overload;

        public ConnectionResult(bool connected)
        {
            this.connected = connected;

            cast = null;
            overload = null;
        }

        public ConnectionResult(ICast cast)
        {
            this.cast = cast;

            connected = true;
            overload = null;
        }

        public ConnectionResult(NodeOverloadContext overload, ICast cast = null)
        {
            this.overload = overload;
            this.cast = cast;

            connected = true;
        }

        public ConnectionResult Combine(ConnectionResult other)
        {
            if (connected != other.connected)
                throw new InvalidOperationException("Cannot combine connection result where one failed and other didn't.\n" +
                    $"First Result: {this}\nSecond Result: {this}");

            if (overload != null && other.overload != null && overload != other.overload)
                throw new InvalidOperationException("Cannot combine two connection results with different overload contexts");

            if (cast != null && other.cast != null)
                throw new InvalidOperationException("Cannot combine two connection results where both have resulted in a cast node");

            if (!connected)
                return this;

            return new ConnectionResult(overload ?? other.overload, cast ?? other.cast);
        }

        public static ConnectionResult Failed => default;
        public static ConnectionResult Success => new ConnectionResult(true);
        public static ConnectionResult Cast(ICast cast) => new ConnectionResult(cast);
        public static ConnectionResult Overload(NodeOverloadContext overload) => new ConnectionResult(overload);

        public override string ToString() => $"Connected: {connected}. Cast: {cast}. Overload: {overload}";
    }
}
