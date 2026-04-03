using FTN.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTN.Services.NetworkModelService.DataModel.Core
{
    public class ConnectivityNode : IdentifiedObject
    {
        private long connectivityNodeContainer = 0;
        private long topologicalNode = 0;
        private List<long> terminals= new List<long>();
        public ConnectivityNode(long globalId) : base(globalId) { }

        public long ConnectivityNodeContainer
        {
            get { return connectivityNodeContainer; }
            set { connectivityNodeContainer = value; }
        }
        public long TopologicalNode
        {
            get { return topologicalNode; }
            set { topologicalNode = value; }
        }
        public List<long> Terminals
        {
            get { return terminals; }
            set { terminals= value; }
        }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                ConnectivityNode x = (ConnectivityNode)obj;
                return ((x.connectivityNodeContainer==this.ConnectivityNodeContainer)&&
                    (x.topologicalNode==this.topologicalNode)&&(CompareHelper.CompareLists(x.terminals, this.terminals)) );   //vracamo true ako nema atributa
            }
            else
            {
                return false;
            }
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override bool HasProperty(ModelCode property)
        {

            switch (property)
            {
                case ModelCode.CONECTIVITYNODE_CONNECTIVITYNC:
                    return true;
                case ModelCode.CONECTIVITYNODE_TOPLOGICALN:
                    return true;
                case ModelCode.CONECTIVITYNODE_TERMINALS:
                    return true;
                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {

                case ModelCode.CONECTIVITYNODE_CONNECTIVITYNC:
                    property.SetValue(connectivityNodeContainer);
                    break;
                case ModelCode.CONECTIVITYNODE_TOPLOGICALN:
                    property.SetValue(topologicalNode);
                    break;
                case ModelCode.CONECTIVITYNODE_TERMINALS:
                    property.SetValue(terminals);
                    break;
                default:
                    base.GetProperty(property);
                    break;
            }
        }

        public override void SetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.CONECTIVITYNODE_CONNECTIVITYNC:
                    connectivityNodeContainer = property.AsReference();
                    break;

                case ModelCode.CONECTIVITYNODE_TOPLOGICALN:
                    topologicalNode = property.AsReference();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
        }


        public override bool IsReferenced
        {
            get
            {
                return terminals.Count != 0 || base.IsReferenced;
            }
        }

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (connectivityNodeContainer != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.CONECTIVITYNODE_CONNECTIVITYNC] = new List<long>();
                references[ModelCode.CONECTIVITYNODE_CONNECTIVITYNC].Add(connectivityNodeContainer);
            }

            if (topologicalNode != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.CONECTIVITYNODE_TOPLOGICALN] = new List<long>();
                references[ModelCode.CONECTIVITYNODE_TOPLOGICALN].Add(topologicalNode);
            }

            if (terminals!= null && terminals.Count != 0 && (refType == TypeOfReference.Target || refType == TypeOfReference.Both))
            {
                references[ModelCode.CONECTIVITYNODE_TERMINALS] = terminals.GetRange(0, terminals.Count);
            }

            base.GetReferences(references, refType);
        }

        //ovdje moze AddReference i Remove 
        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.TERMINAL_CONECTIVITYNODE:
                    terminals.Add(globalId);
                    break;

                default:
                    base.AddReference(referenceId, globalId);
                    break;
            }
        }

        public override void RemoveReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.TERMINAL_CONECTIVITYNODE:

                    if (terminals.Contains(globalId))
                    {
                        terminals.Remove(globalId);
                    }
                    else
                    {
                        CommonTrace.WriteTrace(CommonTrace.TraceWarning, "Entity (GID = 0x{0:x16}) doesn't contain reference 0x{1:x16}.", this.GlobalId, globalId);
                    }

                    break;
                default:
                    base.RemoveReference(referenceId, globalId);
                    break;
            }
        }
    }
}
