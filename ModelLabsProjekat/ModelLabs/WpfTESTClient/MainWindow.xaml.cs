using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using FTN.Common;
using WpfClient;

namespace WpfTESTClient
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<PropertySelectionViewModel> properties = new ObservableCollection<PropertySelectionViewModel>();
        private ObservableCollection<DMSTypePropertyViewModel> dmsTypeProperties = new ObservableCollection<DMSTypePropertyViewModel>();
        private ObservableCollection<DMSTypePropertyViewModel> relatedProperties = new ObservableCollection<DMSTypePropertyViewModel>();
        private ModelResourcesDesc modelResourcesDesc = new ModelResourcesDesc();

        private static readonly (ModelCode Reference, DMSType Target)[] ReferenceMap =
           {
    // ConductingEquipment
           (ModelCode.CONDUCTINGEQUIPMENT_TERMINALS, DMSType.TERMINAL),

    // Terminal
           (ModelCode.TERMINAL_MEASUREMENTS, DMSType.MEASUREMENT),
         (ModelCode.TERMINAL_CONECTIVITYNODE, DMSType.CONECTIVITYNODE),
         (ModelCode.TERMINAL_CONDUCTINGEQUIPMENT, DMSType.SWITCH), // ConductingEquipment → Switch je konkretan

          // Measurement
           (ModelCode.MEASUREMENT_TERMINAL, DMSType.TERMINAL),
            (ModelCode.MEASUREMENT_POWERSR, DMSType.EQUIPMENTCONTAINER),
         // Measurement_PowerSR je apstraktna veza – mapira se na konkretnog naslednika PSR‑a.
          // Ako u modelu koristiš Equipment ili ConductingEquipment kao PSR, stavi tu:
        //(ModelCode.MEASUREMENT_POWERSR, DMSType.EQUIPMENT),

         // ConnectivityNode
         (ModelCode.CONECTIVITYNODE_TERMINALS, DMSType.TERMINAL),
        (ModelCode.CONECTIVITYNODE_CONNECTIVITYNC, DMSType.EQUIPMENTCONTAINER),
        (ModelCode.CONECTIVITYNODE_TOPLOGICALN, DMSType.TOPOLOGICALNODE),

       // TopologicalNode
         (ModelCode.TOPOLOGICALNODE_CONNECTIVITYNS, DMSType.CONECTIVITYNODE),

       // EquipmentContainer
       (ModelCode.EQUIPMENTCONTAINER_EQUIPMENTS, DMSType.SWITCH)
         };


        public MainWindow()
        {
            InitializeComponent();
            ResultsGrid.ItemsSource = properties;
            DMSTypePropertiesGrid.ItemsSource = dmsTypeProperties;
            TargetPropertiesGrid.ItemsSource = relatedProperties;

            try
            {
                using (var konekcija = new Konekcija())
                {
                    var gids = konekcija.GetAllGids();

                    var validGids = gids
                        .Where(id => id > 0)
                        .Select(id => $"0x{id:X16}")
                        .Distinct()
                        .ToList();

                    GidSelector.ItemsSource = validGids;
                    RelatedGidSelector.ItemsSource = validGids;
                }
            }
            catch (Exception ex)
            {
                SelectedValuesBox.Text = $"Greška pri učitavanju GID-ova: {ex.Message}";
            }

            DMSTypeSelector.ItemsSource = new[]
            {
                DMSType.SWITCH,
                DMSType.TERMINAL,
                DMSType.CONECTIVITYNODE,
                DMSType.EQUIPMENTCONTAINER,
                DMSType.MEASUREMENT,
                DMSType.TOPOLOGICALNODE
            };

            RelatedGidSelector.SelectionChanged += RelatedGidSelector_SelectionChanged;
            ReferenceSelector.SelectionChanged += ReferenceSelector_SelectionChanged;
        }

        // TAB 1: Get Values
        private void OnLoadValuesClick(object sender, RoutedEventArgs e)
        {
            string selected = GidSelector.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selected))
            {
                try
                {
                    long gid = long.Parse(selected.Substring(2), System.Globalization.NumberStyles.HexNumber);

                    using (var konekcija = new Konekcija())
                    {
                        var props = modelResourcesDesc.GetAllPropertyIdsForEntityId(gid);
                        var rd = konekcija.GetValues(gid, props);

                        properties.Clear();
                        foreach (var prop in rd.Properties)
                        {
                            properties.Add(new PropertySelectionViewModel
                            {
                                PropertyName = prop.Id.ToString(),
                                Property = prop,
                                IsSelected = false
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    SelectedValuesBox.Text = $"Greška pri učitavanju vrijednosti: {ex.Message}";
                }
            }
            else
            {
                SelectedValuesBox.Text = "Nije izabran validan GID.";
            }
        }

        private void OnShowSelectedClick(object sender, RoutedEventArgs e)
        {
            var selected = properties.Where(p => p.IsSelected).ToList();

            if (selected.Count == 0)
            {
                SelectedValuesBox.Text = "Nijedna vrijednost nije označena.";
                return;
            }

            string msg = string.Join(Environment.NewLine,
                selected.Select(p => $"{p.PropertyName}: {GetPropertyValueAsString(p.Property)}"));

            SelectedValuesBox.Text = msg;
        }

        // TAB 2: Get Extent Values
        private void OnLoadDMSTypePropertiesClick(object sender, RoutedEventArgs e)
        {
            if (DMSTypeSelector.SelectedItem is DMSType selectedType)
            {
                var props = modelResourcesDesc.GetAllPropertyIds(modelResourcesDesc.GetModelCodeFromType(selectedType));

                dmsTypeProperties.Clear();
                foreach (var prop in props)
                {
                    dmsTypeProperties.Add(new DMSTypePropertyViewModel
                    {
                        PropertyName = prop.ToString(),
                        PropertyId = prop,
                        IsSelected = false
                    });
                }
            }
        }

        private void OnShowDMSTypeValuesClick(object sender, RoutedEventArgs e)
        {
            if (DMSTypeSelector.SelectedItem is DMSType selectedType)
            {
                var selectedProps = dmsTypeProperties.Where(p => p.IsSelected).Select(p => p.PropertyId).ToList();

                if (selectedProps.Count == 0)
                {
                    DMSTypeValuesBox.Text = "Nijedno polje nije označeno.";
                    return;
                }

                using (var konekcija = new Konekcija())
                {
                    var rdList = konekcija.GetExtentValues(selectedType, selectedProps);

                    var sb = new StringBuilder();
                    foreach (var rd in rdList)
                    {
                        sb.AppendLine($"Entity GID: 0x{rd.Id:X16}");
                        foreach (var prop in rd.Properties)
                        {
                            if (selectedProps.Contains(prop.Id))
                            {
                                sb.AppendLine($"   {prop.Id}: {GetPropertyValueAsString(prop)}");
                            }
                        }
                        sb.AppendLine();
                    }

                    DMSTypeValuesBox.Text = sb.ToString();
                }
            }
        }

        // TAB 3: Get Related Values
        private void RelatedGidSelector_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (RelatedGidSelector.SelectedItem == null) return;

            long gid = long.Parse(RelatedGidSelector.SelectedItem.ToString().Substring(2),
                                  System.Globalization.NumberStyles.HexNumber);

            DMSType type = (DMSType)((gid >> 32) & 0xFFFF);

            var validRefs = ReferenceMap
                .Where(r => modelResourcesDesc.GetModelCodeFromType(type).ToString().StartsWith(r.Reference.ToString().Split('_')[0]))
                .Select(r => r.Reference)
                .ToList();

            ReferenceSelector.ItemsSource = validRefs;
            ReferenceSelector.SelectedItem = null;
            TargetTypeSelector.ItemsSource = null;
            relatedProperties.Clear();
        }

        private void ReferenceSelector_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ReferenceSelector.SelectedItem == null) return;

            ModelCode propertyId = (ModelCode)ReferenceSelector.SelectedItem;
            DMSType targetType = ReferenceMap.First(r => r.Reference == propertyId).Target;

            TargetTypeSelector.ItemsSource = new[] { targetType };
            TargetTypeSelector.SelectedItem = targetType;

            var props = modelResourcesDesc.GetAllPropertyIds(modelResourcesDesc.GetModelCodeFromType(targetType));

            relatedProperties.Clear();
            foreach (var prop in props)
            {
                relatedProperties.Add(new DMSTypePropertyViewModel
                {
                    PropertyName = prop.ToString(),
                    PropertyId = prop,
                    IsSelected = false
                });
            }
        }

        private void OnGetRelatedValuesClick(object sender, RoutedEventArgs e)
        {
            var selectedProps = relatedProperties.Where(p => p.IsSelected).Select(p => p.PropertyId).ToList();

            if (selectedProps.Count == 0)
            {
                RelatedValuesBox.Text = "Nijedno polje nije označeno.";
                return;
            }

            string selectedGid = RelatedGidSelector.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGid))
            {
                RelatedValuesBox.Text = "Nije izabran GID.";
                return;
            }

            long gid = long.Parse(selectedGid.Substring(2), System.Globalization.NumberStyles.HexNumber);
            ModelCode propertyId = (ModelCode)ReferenceSelector.SelectedItem;

            using (var konekcija = new Konekcija())
            {
                Association assoc = new Association(propertyId, true);
                var rdList = konekcija.GetRelatedValues(gid, assoc, selectedProps);

                if (!rdList.Any())
                {
                    RelatedValuesBox.Text = "Nema povezanih vrijednosti.";
                    return;
                }

                var sb = new StringBuilder();
                foreach (var rd in rdList)
                {
                    sb.AppendLine($"Entity GID: 0x{rd.Id:X16}");
                    foreach (var prop in rd.Properties)
                    {
                        if (selectedProps.Contains(prop.Id))
                        {
                            sb.AppendLine($"   {prop.Id}: {GetPropertyValueAsString(prop)}");
                        }
                    }
                    sb.AppendLine();
                }

                RelatedValuesBox.Text = sb.ToString();
            }
        }

        // Helper metoda
        private string GetPropertyValueAsString(Property prop)
        {
            try
            {
                if (prop.Id == ModelCode.IDOBJ_GID)
                {
                    long gidVal = prop.AsLong();
                    return $"0x{gidVal:X16}";
                }

                if (prop.Type == PropertyType.String)
                    return prop.AsString();
                if (prop.Type == PropertyType.Bool)
                    return prop.AsBool().ToString();
                if (prop.Type == PropertyType.Float)
                    return prop.AsFloat().ToString();
                if (prop.Type == PropertyType.Reference)
                {
                    long refVal = prop.AsReference();
                    return refVal == 0 ? "null" : $"0x{refVal:X16}";
                }
                if (prop.Type == PropertyType.ReferenceVector)
                    return string.Join(", ", prop.AsReferences().Select(r => $"0x{r:X16}"));

                return prop.AsInt().ToString();
            }
            catch
            {
                return prop.ToString();
            }
        }
    }

    // ViewModel za prvi tab
    public class PropertySelectionViewModel
    {
        public string PropertyName { get; set; }
        public Property Property { get; set; }
        public bool IsSelected { get; set; }
    }

    // ViewModel za drugi/treći tab
    public class DMSTypePropertyViewModel
    {
        public string PropertyName { get; set; }
        public ModelCode PropertyId { get; set; }
        public bool IsSelected { get; set; }
    }
}
