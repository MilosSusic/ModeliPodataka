using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FTN.Common;
namespace FTN.Services.NetworkModelService.DataModel.Core
{
    public class Terminal : IdentifiedObject
    {
        private long connectivity_node = 0;
        private long conductingEquipment = 0;
        private List<long> measurements = new List<long>();
        public Terminal(long globalId) : base(globalId) { }

        public long ConnectivityNode
        {
            get { return connectivity_node; }
            set { connectivity_node = value; }
        }
        public long ConductingEquipment
        {
            get { return conductingEquipment; }
            set { conductingEquipment = value; }
        }
        public List<long> Measurement
        {
            get { return measurements; }
            set { measurements = value; }
        }
        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                Terminal x = (Terminal)obj;
                return (x.connectivity_node==this.connectivity_node && 
                       x.conductingEquipment==this.conductingEquipment && CompareHelper.CompareLists(x.measurements, this.measurements));   //vracamo true ako nema atributa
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
                case ModelCode.TERMINAL_CONECTIVITYNODE:
                case ModelCode.TERMINAL_MEASUREMENTS:
                case ModelCode.TERMINAL_CONDUCTINGEQUIPMENT:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.TERMINAL_CONECTIVITYNODE:
                    property.SetValue(connectivity_node);
                    break;

                case ModelCode.TERMINAL_MEASUREMENTS:
                    property.SetValue(measurements);
                    break;
                case ModelCode.TERMINAL_CONDUCTINGEQUIPMENT:
                    property.SetValue(conductingEquipment);
                    break; 
                default:
                    base.GetProperty(property);
                    break;
            }
        }

        public override void SetProperty(Property property)
        {   //ovdje valjda dodajemo samo obicne reference
            switch (property.Id)
            {
                case ModelCode.TERMINAL_CONECTIVITYNODE:
                    connectivity_node = property.AsReference();
                    break;
                case ModelCode.TERMINAL_CONDUCTINGEQUIPMENT:
                    conductingEquipment = property.AsReference();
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
                return measurements.Count != 0 || base.IsReferenced;
            }
        }
        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (connectivity_node!= 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.TERMINAL_CONECTIVITYNODE] = new List<long>();
                references[ModelCode.TERMINAL_CONECTIVITYNODE].Add(connectivity_node);
            }

            if (measurements != null && measurements.Count != 0 && (refType == TypeOfReference.Target || refType == TypeOfReference.Both))
            {
                references[ModelCode.TERMINAL_MEASUREMENTS] = measurements.GetRange(0, measurements.Count);
            }

            base.GetReferences(references, refType);
        }
        //ovdje moze AddR i remove 
        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.MEASUREMENT_TERMINAL:
                    measurements.Add(globalId);
                    break;
                case ModelCode.CONECTIVITYNODE_TERMINALS:    //ovaj slucaj je dodat 
                   connectivity_node = globalId; 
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
                case ModelCode.MEASUREMENT_TERMINAL:

                    if (measurements.Contains(globalId))
                    {
                       measurements.Remove(globalId);
                    }
                    else
                    {
                        CommonTrace.WriteTrace(CommonTrace.TraceWarning, "Entity (GID = 0x{0:x16}) doesn't contain reference 0x{1:x16}.", this.GlobalId, globalId);
                    }

                    break;
                case ModelCode.CONECTIVITYNODE_TERMINALS:
                    if (connectivity_node == globalId)
                    {
                        connectivity_node = 0;
                    }
                    else
                    {
                        CommonTrace.WriteTrace(
                            CommonTrace.TraceWarning,
                            "Entity (GID = 0x{0:x16}) doesn't contain reference 0x{1:x16}.",
                            this.GlobalId,
                            globalId
                        );
                    }
                    break;

                default:
                    base.RemoveReference(referenceId, globalId);
                    break;
            }
        }

    }
}
