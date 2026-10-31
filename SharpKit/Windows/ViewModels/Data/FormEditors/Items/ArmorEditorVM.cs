using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Mutagen.Bethesda.Skyrim;

namespace SharpKit.Windows.ViewModels.Data.FormEditors.Items;

public partial class ArmorEditorVM : ObservableObject
{
    [ObservableProperty] public partial Armor LocalCopy { get; set; }
    
    [ObservableProperty] public partial IObjectEffectGetter? ObjectEffect { get; set; }
    
    [ObservableProperty] public partial IArmorGetter? TemplateArmor { get; set; }
    
    [ObservableProperty] public partial IEquipTypeGetter? EquipType { get; set; }
    
    [ObservableProperty] public partial IImpactDataSetGetter? BashImpactData { get; set; }
    
    [ObservableProperty] public partial IMaterialTypeGetter? BlockMaterial { get; set; }
    
    [ObservableProperty] public partial IRaceGetter? Race { get; set; }
    
    [ObservableProperty] public partial IModelGetter? WorldModelMale { get; set; }
    
    [ObservableProperty] public partial IModelGetter? WorldModelFemale { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IKeywordGetter> Keywords { get; set; }
    
    [ObservableProperty] public partial uint BipedFlags { get; set; }
    
    [ObservableProperty] public partial bool IsPlayable { get; set; }
    
    public Lazy<List<IObjectEffectGetter>?> Enchantments { get; private init; } = PluginFileManager.Enchantments;
    public Lazy<List<IArmorGetter>?> Armors { get; private init; } = PluginFileManager.Armors;
    public Lazy<List<IEquipTypeGetter>?> EquipTypes { get; private init; } = PluginFileManager.EquipTypes;
    public Lazy<List<IImpactDataSetGetter>?> BashDatas { get; private init; } = PluginFileManager.BashDatas;
    public Lazy<List<IMaterialTypeGetter>?> BlockMaterials { get; private init; } = PluginFileManager.BlockMaterials;
    public Lazy<List<IRaceGetter>?> Races { get; private init; } = PluginFileManager.Races;

    public ArmorType[] ArmorTypes { get; private init; } = Enum.GetValues<ArmorType>();
}