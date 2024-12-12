using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HCML.Data.ViewModels;

namespace HCML.Web.Models
{
    public class AssetHierarchy
    {
        public IEnumerable<HCMLField> Fields
        {
            get;
            set;
        }
    }

    //public class AssetRegisterMenu
    //{
    //    public AssetRegisterMenu(IEnumerable<AssetGrouping> groupings)
    //    {
    //        foreach (var field in groupings)
    //        {
    //            if (field.SubGroup != null)
    //                Menus.Add(new AssetMenu(field.GroupName, field.ID, field.SubGroup));
    //            else
    //                Menus.Add(new AssetMenu(field.GroupName, field.ID));

    //        }

    //    }
    //    public AssetRegisterMenu(ICollection<AssetMenu> menus)
    //    {
    //        Menus = menus;
    //    }

    //    public ICollection<AssetMenu> Menus { get; set; } = new List<AssetMenu>();

    //}

    //public class AssetMenu
    //{
    //    public AssetMenu(string title, string iD, ICollection<AssetGrouping> SubGroup)
    //    {

    //        Title = title;
    //        ID = iD;
    //        foreach (var item in SubGroup)
    //        {
    //            if (item != null)
    //                SubMenu.Add(new AssetMenu(item.GroupName, item.ID));
    //        }


    //    }
    //    public AssetMenu(string title, string iD)
    //    {
    //        Title = title;
    //        ID = iD;
    //    }
    //    public AssetMenu(string title, string iD, ICollection<AssetMenu> subMenu)
    //    {
    //        Title = title;
    //        ID = iD;
    //        SubMenu = subMenu;
    //    }

    //    private string _title;
    //    public string Title
    //    {
    //        get
    //        {
    //            if (_title.ToLower().Contains("safety"))
    //                return "Safety";
    //            else if (_title.ToLower().Contains("elec"))
    //                return "Electrical";
    //            else if (_title.ToLower().Contains("mech"))
    //                return "Mechanical";
    //            else if (_title.ToLower().Contains("inst"))
    //                return "Instrument";
    //            else
    //                return _title;
    //        }
    //        set
    //        {
    //            _title = value;
    //        }
    //    }
    //    public string ID { get; set; }

    //    public ICollection<AssetMenu> SubMenu { get; set; } = new List<AssetMenu>();


    //}




    public class HCMLMenu
    {
        private ReadOnlyCollection<HCMLField> _hcmlFields;
        private ReadOnlyCollection<HCMLPipeline> _hcmlPipelines;

        public HCMLMenu(HCMLField[] fields, HCMLPipeline[] pipelines)
        {
            _hcmlFields = new ReadOnlyCollection<HCMLField>(fields);
            _hcmlPipelines = new ReadOnlyCollection<HCMLPipeline>(pipelines);
        }

        public HCMLMenu()
        {
            _hcmlFields = new ReadOnlyCollection<HCMLField>(Array.Empty<HCMLField>());
            _hcmlPipelines = new ReadOnlyCollection<HCMLPipeline>(Array.Empty<HCMLPipeline>());

        }
        public ReadOnlyCollection<HCMLField> GetHcmlFields()
        {
            return _hcmlFields;
        }

        public ReadOnlyCollection<HCMLPipeline> GetHcmlPipelines()
        {
            return _hcmlPipelines;
        }
    }

    public class HCMLPipeline
    {

        public HCMLPipeline(string name, int pipeid)
        {
            Name = name;
            PipeId = pipeid;
        }

        public int PipeId { get; set; }

        public string Name { get; set; }
    }
    public class HCMLField
    {
        public string Name { get; set; }

        public int Id { get; set; }

        public HCMLField(string name, int id)
        {
            Name = name;
            Id = id;
        }

    }
}