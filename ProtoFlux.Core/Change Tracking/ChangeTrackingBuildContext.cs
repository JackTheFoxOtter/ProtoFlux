using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    internal class ChangeTrackingBuildContext
    {
        public bool HasConflicts => _currentConflicts.Count > 0;

        HashSet<NodeGroup> _currentlyProcessing = new HashSet<NodeGroup>();
        HashSet<NodeGroup> _currentConflicts = new HashSet<NodeGroup>();

        public bool ContainsCurrentlyProcessing(NodeGroup group)
        {
            if (!group.ChangeTrackingBuilt)
                throw new InvalidOperationException("Cannot check if the change tracking data hasn't been built");

            foreach (var processing in _currentlyProcessing)
                if (group.ContainsNestedGroup(processing))
                    return true;

            return false;
        }

        public bool TryNestInto(NodeGroup group)
        {
            if (_currentlyProcessing.Add(group))
                return true;

            // must add to the list of conflicts - the results can be saved only for the top-most version of the node
            // that resulted in a conflict
            _currentConflicts.Add(group);

            return false;
        }

        public void NestOut(NodeGroup group)
        {
            _currentlyProcessing.Remove(group);
            _currentConflicts.Remove(group);
        }
    }
}
