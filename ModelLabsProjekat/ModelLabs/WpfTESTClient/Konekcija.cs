using FTN.Common;
using FTN.ServiceContracts;
using System;
using System.Collections.Generic;

namespace WpfClient
{
    public class Konekcija : IDisposable
    {
        private static NetworkModelGDAProxy gdaProxy = null;
        private ModelResourcesDesc modelResourcesDesc = new ModelResourcesDesc();

        public Konekcija()
        {
            if (gdaProxy == null)
            {
                gdaProxy = new NetworkModelGDAProxy("NetworkModelGDAEndpoint");
                try
                {
                    gdaProxy.Open();
                }
                catch (Exception ex)
                {
                    throw new Exception("Ne mogu da otvorim GDA proxy konekciju.", ex);
                }
            }
        }

        /// <summary>
        /// Vrati sve GID-ove iz modela (preskače MASK_TYPE).
        /// </summary>
        public List<long> GetAllGids()
        {
            List<long> ids = new List<long>();
            List<ModelCode> props = new List<ModelCode> { ModelCode.IDOBJ_GID };

            foreach (DMSType type in Enum.GetValues(typeof(DMSType)))
            {
                if (type == DMSType.MASK_TYPE) continue;

                int iteratorId = gdaProxy.GetExtentValues(modelResourcesDesc.GetModelCodeFromType(type), props);
                int count = gdaProxy.IteratorResourcesLeft(iteratorId);

                while (count > 0)
                {
                    List<ResourceDescription> rds = gdaProxy.IteratorNext(100, iteratorId);
                    foreach (var rd in rds)
                    {
                        ids.Add(rd.Id);
                    }
                    count = gdaProxy.IteratorResourcesLeft(iteratorId);
                }

                gdaProxy.IteratorClose(iteratorId);
            }

            return ids;
        }

        /// <summary>
        /// Vrati vrednosti za dati GID.
        /// </summary>
        public ResourceDescription GetValues(long globalId, List<ModelCode> props)
        {
            return gdaProxy.GetValues(globalId, props);
        }

        /// <summary>
        /// Vrati sve instance za dati tip.
        /// </summary>
        public List<ResourceDescription> GetExtentValues(DMSType type, List<ModelCode> props)
        {
            List<ResourceDescription> result = new List<ResourceDescription>();
            int iteratorId = gdaProxy.GetExtentValues(modelResourcesDesc.GetModelCodeFromType(type), props);
            int count = gdaProxy.IteratorResourcesLeft(iteratorId);

            while (count > 0)
            {
                result.AddRange(gdaProxy.IteratorNext(100, iteratorId));
                count = gdaProxy.IteratorResourcesLeft(iteratorId);
            }

            gdaProxy.IteratorClose(iteratorId);
            return result;
        }

        /// <summary>
        /// Vrati povezane vrednosti za dati GID i asocijaciju.
        /// </summary>
        public List<ResourceDescription> GetRelatedValues(long sourceGlobalId, Association association, List<ModelCode> props)
        {
            List<ResourceDescription> result = new List<ResourceDescription>();
            int iteratorId = gdaProxy.GetRelatedValues(sourceGlobalId, props, association);
            int count = gdaProxy.IteratorResourcesLeft(iteratorId);

            while (count > 0)
            {
                result.AddRange(gdaProxy.IteratorNext(100, iteratorId));
                count = gdaProxy.IteratorResourcesLeft(iteratorId);
            }

            gdaProxy.IteratorClose(iteratorId);
            return result;
        }

        public void Dispose()
        {
            if (gdaProxy != null)
            {
                try
                {
                    gdaProxy.Close();
                }
                catch { }
                gdaProxy = null;
            }
        }
    }
}
