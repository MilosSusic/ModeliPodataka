using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTN.Services.NetworkModelService.DataModel.Topology
{
    public class TopologicalNode : IdentifiedObject
    {
        private List<long> connectivityNodes = new List<long>();
        public TopologicalNode(long globalId) : base(globalId) { }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                TopologicalNode x = (TopologicalNode)obj;
                return (CompareHelper.CompareLists(x.connectivityNodes, this.connectivityNodes));   //vracamo true ako nema atributa
            }
            else
            {
                return false;
            }
        }
        public List<long> ConnectivityNode
        {
            get { return connectivityNodes; }
            set { connectivityNodes = value; }
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }


        public override bool HasProperty(ModelCode property)
        {

            switch (property)
            {
                case ModelCode.TOPOLOGICALNODE_CONNECTIVITYNS:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
               
                case ModelCode.TOPOLOGICALNODE_CONNECTIVITYNS:
                    property.SetValue(connectivityNodes);
                    break;

                default:
                    base.GetProperty(property);
                    break;
            }
        }

        public override void SetProperty(Property property)
        {    
            //ovdje ne dodajemo nista ide samo lista obicna referenca ili atribut
            base.SetProperty(property);
        }


        public override bool IsReferenced
        {
            get
            {
                return connectivityNodes.Count != 0 || base.IsReferenced;
            }
        }

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (connectivityNodes!= null && connectivityNodes.Count != 0 && (refType == TypeOfReference.Target || refType == TypeOfReference.Both))
            {
                references[ModelCode.TOPOLOGICALNODE_CONNECTIVITYNS] = connectivityNodes.GetRange(0, connectivityNodes.Count);
            }

            base.GetReferences(references, refType);
        }
        //ovdje moze AddR i remove 
        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.CONECTIVITYNODE_TOPLOGICALN:
                    connectivityNodes.Add(globalId);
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
                case ModelCode.CONECTIVITYNODE_TOPLOGICALN:

                    if (connectivityNodes.Contains(globalId))
                    {
                        connectivityNodes.Remove(globalId);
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
