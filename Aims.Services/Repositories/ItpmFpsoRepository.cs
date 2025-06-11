using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;

namespace Aims.Application.Repositories
{
    public sealed class ItpmFpsoRepository : GenericRepository<ItpmFpso>
    {
        public ItpmFpsoRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public IEnumerable<ItpmData> ItpmFpso(DateTime start , DateTime end)
        {
            var data = (from i in Context.Itpm_Fpso
                        where i.DateStamp>=start && i.DateStamp<=end
                        select new ItpmData(i.Month, i.AllPm, i.Compliance)).ToList();
            return data;
        }
        public int BulkCreate(IEnumerable<ItpmFileDetail> records)
        {
            List<ItpmFpso> re = new List<ItpmFpso>(records.Count());
            re = records.Select(d=> new ItpmFpso(d.Bulan, d.Tahun, d.Compliance, d.AllPM)).ToList();
            Context.AddRange(re);
            return Context.SaveChanges();
        }

        public int Remove(int id)
        {
            Delete(id);
            return Context.SaveChanges();
        }

        public int Edit(ItpmFpso data)
        {
            data.SetDate();
            Update(data);
            return Context.SaveChanges();
        }
        public string[] AllYears()
        {
            int[] years = (from a in Context.Itpm_Fpso
                              orderby a.Year descending
                              select a.Year).ToArray();

            return years.Select(d=> d.ToString()).Distinct().ToArray();
        }
    }
    public sealed class ItpmAllAssetRepository : GenericRepository<ItpmAllAsset>
    {
        public ItpmAllAssetRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }

        public int BulkCreate(IEnumerable<ItpmFileDetail> records)
        {
            List<ItpmAllAsset> re = new List<ItpmAllAsset>(records.Count());
            re = records.Select(d => new ItpmAllAsset(d.Bulan, d.Tahun, d.Compliance, d.AllPM)).ToList();
            Context.AddRange(re);
            return Context.SaveChanges();
        }

        public int Remove(int id)
        {
            Delete(id);
            return Context.SaveChanges();
        }

        public IEnumerable<ItpmData> ItpmAllAsset(DateTime start, DateTime end)
        {
            var data = (from i in Context.Itpm_AllAsset
                        where i.DateStamp >= start && i.DateStamp <= end
                        select new ItpmData(i.Month, i.AllPm, i.Compliance)).ToList();
            return data;
        }

        public int Edit(ItpmAllAsset data)
        {
           data.SetDate();
            Update(data);
            return Context.SaveChanges();
        }

        public string[] AllYears()
        {
            int[] years = (from a in Context.Itpm_AllAsset
                              orderby a.Year descending
                              select a.Year ).ToArray();
            return years.Select(d=> d.ToString()).Distinct().ToArray();
        }
    }
}