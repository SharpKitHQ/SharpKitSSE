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

    [ObservableProperty] public partial ObservableCollection<IKeywordGetter> Keywords { get; set; } = [];

    [ObservableProperty] public partial ObservableCollection<IArmorAddonGetter> Armature { get; set; } = [];
    
    [ObservableProperty] public partial uint BipedFlags { get; set; }
    
    [ObservableProperty] public partial bool IsPlayable { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IObjectEffectGetter>? Enchantments { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IArmorGetter>? Armors { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IEquipTypeGetter>? EquipTypes { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IImpactDataSetGetter>? BashDatas { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IMaterialTypeGetter>? BlockMaterials { get; set; }
    
    [ObservableProperty] public partial ObservableCollection<IRaceGetter>? Races { get; set; }

    [ObservableProperty] public partial ObservableCollection<IScriptEntryGetter>? Scripts { get; set; }
    

    public ArmorType[] ArmorTypes { get; private init; } = Enum.GetValues<ArmorType>();
}