using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public readonly struct InsertedConversion
    {
        /// <summary>
        /// Instance of the conversion node that was inserted
        /// </summary>
        public readonly INode conversion;

        /// <summary>
        /// Which node it was inserted for
        /// </summary>
        public readonly INode targetNode;

        /// <summary>
        /// Which input of the node it was inserted for
        /// </summary>
        public readonly ElementRef targetInput;

        public InsertedConversion(INode conversion, INode targetNode, ElementRef targetInput)
        {
            this.conversion = conversion;
            this.targetNode = targetNode;
            this.targetInput = targetInput;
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
        /// If a new conversion (cast or otherwise) nodes were inserted, they'll be referenced here
        /// </summary>
        public readonly List<InsertedConversion> conversions;

        /// <summary>
        /// If the node was overloaded for the connection, this will hold the information about the
        /// overloaded types
        /// </summary>
        public readonly NodeOverloadContext overload;

        public ConnectionResult(bool connected, string failReason = null)
        {
            this.connected = connected;

            conversions = null;
            overload = null;
            this.failReason = failReason;
        }

        public ConnectionResult(InsertedConversion conversion)
        {
            if (conversion.conversion != null)
                this.conversions = new List<InsertedConversion>() { conversion };
            else
                this.conversions = null;

            connected = true;
            overload = null;
            failReason = null;
        }

        public ConnectionResult(List<InsertedConversion> conversions)
        {
            this.conversions = conversions;

            connected = true;
            overload = null;
            failReason = null;
        }

        public ConnectionResult(NodeOverloadContext overload, List<InsertedConversion> conversions)
        {
            this.overload = overload;
            this.conversions = conversions;

            connected = true;

            failReason = null;
        }

        public ConnectionResult(NodeOverloadContext overload, InsertedConversion conversion = default)
        {
            this.overload = overload;

            if (conversion.conversion != null)
                this.conversions = new List<InsertedConversion>() { conversion };
            else
                this.conversions = null;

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

            List<InsertedConversion> newConversions;

            if (conversions != null && other.conversions != null)
            {
                newConversions = new List<InsertedConversion>(conversions);
                newConversions.AddRange(other.conversions);
            }
            else
                newConversions = conversions ?? other.conversions;

            if (!connected)
                return this;

            return new ConnectionResult(overload ?? other.overload, newConversions);
        }

        public ConnectionResult AddInsertedConversion(InsertedConversion conversion)
        {
            if (!connected)
                throw new InvalidOperationException("Cannot add inserted conversion to result that has failed to connnect");

            if (conversions == null)
                return new ConnectionResult(overload, new List<InsertedConversion>() { conversion });

            var newConversions = new List<InsertedConversion>(conversions);
            newConversions.Add(conversion);

            return new ConnectionResult(overload, newConversions);
        }

        public static ConnectionResult Failed(string reason) => new ConnectionResult(false, reason);
        public static ConnectionResult Success => new ConnectionResult(true);
        public static ConnectionResult Conversion(InsertedConversion conversion) => new ConnectionResult(conversion);
        public static ConnectionResult Conversions(List<InsertedConversion> conversions) => new ConnectionResult(conversions);
        public static ConnectionResult Overload(NodeOverloadContext overload) => new ConnectionResult(overload, overload.InsertedCasts);

        public override string ToString() => $"Connected: {connected}. Casts: {conversions?.Count ?? 0}. Overload: {overload}. FailReason: {failReason}";
    }
}
