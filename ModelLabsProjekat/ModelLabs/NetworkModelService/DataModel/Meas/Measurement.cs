using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FTN.Services.NetworkModelService.DataModel.Meas
{
    public class Measurement : IdentifiedObject
    {
        private long power_system_recource = 0;  //ovo su one dvije reference sto ime
        private long terminal = 0;

        public Measurement(long globalId) : base(globalId) { }

        public long PowerSystemResource
        {
            get { return power_system_recource; }
            set { power_system_recource = value; }
        }

        public long Terminal
        {
            get { return terminal; }
            set { terminal= value; }
        }
        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                Measurement x = (Measurement)obj;
                return (x.power_system_recource==this.power_system_recource && x.terminal==this.terminal);   //vracamo true ako nema atributa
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
                case ModelCode.MEASUREMENT_POWERSR:
                case ModelCode.MEASUREMENT_TERMINAL:
                    return true;

                default:
                    return base.HasProperty(property);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.MEASUREMENT_POWERSR:
                    property.SetValue(power_system_recource);
                    break;

                case ModelCode.MEASUREMENT_TERMINAL:
                    property.SetValue(terminal);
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
                case ModelCode.MEASUREMENT_POWERSR:
                    power_system_recource = property.AsReference();
                    break;

                case ModelCode.MEASUREMENT_TERMINAL:
                    terminal = property.AsReference();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
        }
        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (power_system_recource != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.MEASUREMENT_POWERSR] = new List<long>();
                references[ModelCode.MEASUREMENT_POWERSR].Add(power_system_recource);
            }
            if (terminal != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.MEASUREMENT_TERMINAL] = new List<long>();
                references[ModelCode.MEASUREMENT_TERMINAL].Add(terminal);
            }



            base.GetReferences(references, refType);
        }
    }
}
