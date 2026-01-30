using Aims.DataPersistence.EntityTypeConfigs;
using HCML.Data.Models;
using HCML.Mechanical.Models;
using HCML.Pipeline.Models;
using HCML.Proto.Base;
using HCML.Structure.Models;
using HCML.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;


namespace Aims.DataPersistence
{
    public class AimsDb : DbContext
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //builder.Entity<WorkPackItem>()
            //.HasOne(d=> d.WorkPack)
            //.WithMany(d=> d.WorkPackItems);

            builder.Entity<AssesmentData>()
                .HasOne(d=> d.AssesmentRun)
                .WithMany(d=> d.AssesmentDatas);
            builder.Entity<AssesmentDataDetail>()
               .HasOne(d => d.AssesmentData)
               .WithMany(d => d.AssesmentDataDetails);

            builder.Entity<AssesmentDataInspectionDetail>()
               .HasOne(d => d.AssesmentData)
               .WithMany(d => d.AssesmentDataInspectionDetails);

            builder.Entity<PileCapacityAnalysis>()
               .HasOne(d => d.Platform)
               .WithMany(d => d.PileCapacityAnalysis);


            #region platform_inspectiondata

            builder.Entity<InspectionData>()
                .HasOne(d => d.Platform)
                .WithMany(a => a.InspectionDatas);

            builder.Entity<InspectionDataMarineGrowth>()
                .HasOne(d=> d.InspectionData)
                .WithMany(d=> d.MarineGrowths);

            builder.Entity<InspectionDataCathodicProtection>()
                .HasOne(d=> d.InspectionData)
                .WithMany(a=>a.CathodicProtections);

            builder.Entity<InspectionDataAnodeSurvey>()
               .HasOne(d => d.InspectionData)
               .WithMany(a => a.AnodeSuveries);
            builder.Entity<InspectionDataScourSurvey>()
                .HasOne(d => d.InspectionData)
               .WithMany(a => a.ScourSurveys);
            builder.Entity<InspectionDataWallThicknes>()
                .HasOne(d=> d.InspectionData)
                .WithMany(a=> a.WallThicknes);

            builder.Entity<PlatformDependency>()
                .HasOne(d=> d.Platform)
                .WithMany(a=>a.PlatformDependencies);

            builder.Entity<DesignWaterDepth>()
                .HasOne(d => d.Platform)
                .WithMany(a => a.WaterDepth);

            #endregion


            builder.Entity<PipelineMethodologyInspectionInterval>()
                .HasOne(d=> d.PipelineMethodologyInspection)
                .WithMany(d=> d.PipelineMethodologyInspectionIntervals);
            builder.Entity<PipelineMethodologyInspection>()
                .HasOne(d=> d.PipelineMethodology)
                .WithMany(d=> d.MethodologyInspections);

            builder.Entity<PipelineRbiRun>()
                .HasOne(d=> d.PipelineMethodology)
                .WithMany(d=> d.PipelineRbiRuns);
            
            builder.Entity<PipelineRbiRunItem>()
              .HasOne(d => d.Pipeline)
              .WithMany(d => d.PipelineRbiRuns);

            builder.Entity<PipelineRbiRunItem>()
            .HasOne(d=> d.PipelineRbiRun)
            .WithMany(d=> d.PipelineRbiRunItems);

            builder.Entity<PipelineRbiRunInspectionDetail>()
                .HasOne(p => p.PipelineRbiRunItem)
                .WithMany(p => p.InspectionDataDetails);

            builder.Entity<PipelineRbiRunData>()
               .HasOne(d => d.PipelineRbiRunItem)
               .WithMany(d => d.PipelineRbiRunDatas);

            #region equipments

            builder.Entity<FunctionalLocation>()
                .HasOne<Area>(s=> s.Area)
                .WithMany(s=> s.FunctionalLocations);

            builder.Entity<Equipment>()
                .HasOne<FunctionalLocation>(s=> s.FunctionalLocation)
                .WithMany(s=> s.Equipments);

            builder.Entity<Equipment>()
                .HasIndex(s=> s.SAPNumber)
                .IsUnique(true);

            builder.Entity<Equipment>()
                .HasIndex(s => s.FuncLoc)
                .IsUnique(false);

            builder.Entity<Equipment>()
                .HasOne(d => d.MechanicalComponent)
                .WithOne().HasForeignKey<MechanicalComponent>("EquipmentId");
            
            builder.Entity<Equipment>()
                .HasOne(d => d.Crane)
                .WithOne().HasForeignKey<HCML.Structure.Models.Crane>("EquipmentId");
            
            builder.Entity<Equipment>()
                .HasOne(d => d.Platform)
                .WithOne().HasForeignKey<Platform>("EquipmentId");
            
            builder.Entity<Equipment>()
                .HasOne(d => d.Pipeline)
                .WithOne().HasForeignKey<Pipeline>("EquipmentId");

            builder.Entity<Equipment>()
                .HasOne(d => d.Psv)
                .WithOne().HasForeignKey<PSVComponent>("EquipmentId");
            
            builder.Entity<WorkPackItem>()
                .HasOne<Equipment>("Equipment")
                .WithMany(d=> d.WorkPackItems);

            builder.Entity<WorkPack>()
                .HasOne<Equipment>("Equipment")
                .WithMany(d => d.WorkPacks);

            builder.Entity<AssetIntegrityStatus>()
                .HasOne<WorkPack>(d => d.WorkPack)
                .WithMany(d => d.AssetIntegrityStatuses);
            
            builder.Entity<WorkPack>()
                .HasIndex(d => d.WpNumber);


            #endregion equipments

            builder.Entity<WorkOrder>()
                .HasOne(d=> d.SyncOperation)
                .WithMany(s=> s.WorkOrders);

            builder.Entity<SapNotificationV2>()
                .HasOne(d => d.SyncOperation)
                .WithMany()
                .HasForeignKey(d => d.SyncOperationID);



            builder.Entity<PipelineSection>()
                .HasOne<Pipeline>(s => s.Pipeline)
                .WithMany(s => s.PipeSections);
            builder.Entity<PipelineSection>()
                .HasMany<MarineGrowth>(s => s.MarineGrowths)
                .WithOne(s => s.PipelineSection);
            builder.Entity<PipelineSection>()
                .HasMany<FreeSpan>(s => s.FreeSpans)
                .WithOne(s => s.PipelineSection);
            builder.Entity<PipelineSection>()
                .HasMany<PipelineCathodicProtection>(s => s.PipelineCathodicProtections)
                .WithOne(s => s.PipelineSection);

            builder.Entity<CraneCriticalComponentInspection>()
                .HasOne(d => d.Crane)
                .WithMany(d => d.CriticalComponentInspections);
            builder.Entity<CraneReportFile>()
                .HasOne(d => d.Crane)
                .WithMany(d => d.ReportFiles);
            
            builder.Entity<CraneRbiRun>()
                .HasOne(d=> d.Methodology)
                .WithMany(d=> d.RbiRuns);

            builder.Entity<CraneRbiResult>()
                .HasOne(d => d.CraneRbiRun)
                .WithMany(d => d.CraneRbiResults);

            builder.Entity<CraneRbiResult>()
                .HasOne(d => d.Crane)
                .WithMany(d => d.CraneRbiResults);

            builder.Entity<HCML.Structure.Models.Crane>()
                .HasOne(d=> d.Platform)
                .WithMany(d=> d.Cranes);

            builder.Entity<CraneRbiResultInspectionDetails>()
                .HasOne(d=> d.CraneRbiResult)
                .WithMany(c=> c.CraneRbiResultInspectionDetails);


            //builder.Entity<Pipeline.Models.Pipeline>()
            //    .HasOne<Area>(s=> new Area{ID= s.AreaID })
            //    .WithMany(s=> s.Pipelines);
            builder.Entity<RBIAssesmentScore>(table =>
            {
                table.HasIndex(d=> d.PlatformMethodologyID).IsUnique(false);
                table.HasIndex(d => d.AssesmentType).IsUnique(false);
                table.HasIndex(d => d.BinLetter).IsUnique(false);

            });

            builder.Entity<MechanicalComponent>(table =>
            {
                table.HasIndex(d => d.Identifier).IsUnique();
                table.HasIndex(d => new { d.FuncLoc, d.Identifier }).IsUnique();
                //.HasIndex(d=> d.SystemID).is
            });
            builder.Entity<Platform>(table =>
            {
                table.HasIndex(d => new { d.FuncLoc, d.Name }).IsUnique();
                table.HasIndex(d => d.Name).IsUnique();
            });

            builder.Entity<Pipeline>(entity =>
            {
                entity.HasKey(e => e.PipelineId);
                entity.HasIndex(d => new { d.FuncLoc, d.PipelineName }).IsUnique();

            });
            builder.Entity<AimsUser>(table =>
            {
                table.HasIndex(d => d.UserName).IsUnique();
                table.HasIndex(d => d.Email).IsUnique();
            });
           


            builder.Entity<AimsRole>().Ignore(d => d.UserRoles);
            builder.Entity<AimsRole>().HasData(new AimsRole[] {
                SeedData.RoleAdmin,
                SeedData.RoleSuperAdmin,
                SeedData.RoleUser,
                SeedData.RolePipeline,
                SeedData.RolePlatform,
                SeedData.RoleMechanical,
                });
            builder.Entity<AimsUser>().HasData(
                new
                {
                    FirstName = "Gadael",
                    LastName = "Sedubun",
                    Email = "gsedubun@gmail.com",
                    IsActive = true,
                    Password = EncodeDecode.Encrypt("makanlemper123!"),
                    UserName = "gadael",
                    ID = 1,
                    CreatedOn = DateTime.Parse("2020-10-01"),
                    CreatedBy = "system",
                    //UserRoles = new[] { SeedData.UR_Admin }
                }

            );

            builder.Entity<AimsUserRole>().HasData(
                new  { ID = 1, RoleID = SeedData.RoleAdmin.ID, UserID = SeedData.UserGadael.ID },
                new { ID = 2, RoleID = SeedData.RoleSuperAdmin.ID, UserID = SeedData.UserGadael.ID },
                new { ID = 3, RoleID = SeedData.RoleUser.ID, UserID = SeedData.UserGadael.ID }
            );


            builder.Entity<Area>().HasData(new Area { ID = 1, Name = "BD" });

            builder.ApplyConfiguration(new MechanicalConfiguration());
            builder.ApplyConfiguration(new FluidHmbDataConfiguration());
            builder.ApplyConfiguration(new PlatformDataConfiguration());
            builder.ApplyConfiguration(new PipelineDataConfiguration());
            builder.ApplyConfiguration(new PlatformInspectDataConfiguration());
            builder.ApplyConfiguration(new PsvComponentConfiguration());
            
            builder.ApplyConfiguration(new CraneConfiguration());
            builder.ApplyConfiguration(new CraneComponentInspectionConfiguration());
            builder.ApplyConfiguration(new CraneMethodologyConfiguration());
            builder.ApplyConfiguration(new CraneMethodologyScoreConfiguration());

            builder.ApplyConfiguration(new RcmAssetConfiguration());
            builder.ApplyConfiguration(new AuditEventConfiguration());

            builder.ApplyConfiguration(new ManHourConfiguration());
        }
        // public AimsDb()
        // {
        //
        // }
        public AimsDb(DbContextOptions<AimsDb> options)
            : base(options)
        {
        }

        public DbSet<ManHour>? ManHours { get;set;}
        public DbSet<AuditEvent>? AuditEvents { get;set;}
        public DbSet<WorkPack>? WorkPacks{get;set;}
        public DbSet<WorkPackItem> WorkPackItems{get;set;}

        public DbSet<AssetIntegrityStatus> AssetIntegrityStatuses { get; set; }
        
        public  DbSet<HcmlDocument> DocumentRepositories { get; set; }
        public DbSet<FunctionalLocation> FunctionalLocations { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<SyncOperation> SapSyncOperations { get; set; }
        public DbSet<WorkOrder> SapWorkOrders { get; set; }
        public DbSet<SapNotification> SapNotifications { get;set;}
        public DbSet<SapNotificationV2> SapNotificationV2s { get;set;}
        public DbSet<ReliabilityData> ReliabilityDatas { get;set;}


        public DbSet<AimsRole> Roles { get; set; }

        public DbSet<AimsUserRole> UserRoles { get; set; }
        public DbSet<AimsUser> Users { get; set; }
        public DbSet<Area> Areas { get; set; }

        #region mechanicalStatic
        public DbSet<MechanicalComponent> MeComponents { get; set; }
        public DbSet<ComponentCof> ME_ComponentCofs { get; set; }
        public DbSet<ComponentPof> ME_ComponentPofs { get; set; }

        public DbSet<PSVComponent> PSVComponents { get; set; }

        public DbSet<FluidHMBData> ME_FluidHMBDatas { get; set; }

        public DbSet<HCFluidProperties> ME_HCFluidProperties { get; set; }
        public DbSet<MechanicalComponentInspection> ME_ComponentInspections { get; set; }
        #endregion

        #region RCM

        public DbSet<RCMAsset> RcmAssets { get; set; }

        public DbSet<RCMAssetMaintenanceTask> RCMAssetMaintenanceTasks { get;set;}
        public DbSet<RCMAssetRecertificationTask> RCMAssetRecertificationTasks { get;set;}
        // public DbSet<RCMTaskList> RcmTaskLists { get; set; }
        public DbSet<RCMMaintenanceTaskList> RCMMaintenanceTaskLists { get; set; }
        public DbSet<RCMRecertificationTaskList> RCMRecertificationTaskLists { get; set; }

        #endregion

        #region pipeline
        public DbSet<Pipeline> Pipelines { get; set; }
        public DbSet<PipelineSection> Pipeline_Sections { get; set; }
        public DbSet<Pipeline3rdDamageFactor> Pipeline_3RdDamageFactors { get; set; }
        public DbSet<DamageHistory> Pipeline_DamageHistories { get; set; }
        public DbSet<MarineGrowth> Pipeline_MarineGrowths { get; set; }
        public DbSet<PipelineCathodicProtection> Pipeline_CathodicProtections { get; set; }
        public DbSet<Stability> Pipeline_Stabilities { get; set; }
        public DbSet<FreeSpan> Pipeline_FreeSpans { get; set; }
        
        //public DbSet<SeismicData> PipelineSeismicDatas { get; set; }
        // public DbSet<PipelineAssesmentRun> Pipeline_AssesmentRuns { get; set; }
        //
        // public DbSet<PipelineAssesmentData> Pipeline_AssesmentDatas { get; set; }
        // public DbSet<PipelineAssesmentDataDetail> Pipeline_AssesmentDataDetails { get; set; }


        public DbSet<PipelineMethodology> Pipeline_Methodologies { get; set; }

        public DbSet<PipelineMethodologyInspection> Pipeline_MethodologyInspections { get; set; }

        public DbSet<PipelineMethodologyInspectionInterval> Pipeline_MethodologyInspectionIntervals { get; set; }
        
        public DbSet<PipelineRbiRunInspectionDetail> Pipeline_RbiRunInspectionDetails { get; set; }
        public DbSet<PipelineRbiRunItem> Pipeline_RbiRunItems { get; set; }
        public DbSet<PipelineRbiRun> Pipeline_RbiRuns { get;set;}
        public DbSet<PipelineRbiRunData> Pipeline_RbiRunDatas { get; set; }

        ///
        /// TODO Pipeline_RBIAssesmentScores, Pipeline_ScoreWeights
        /// create DbSets for Pipeline_RBIAssesmentScores, Pipeline_ScoreWeights
        ///


        #endregion

        public DbSet<ItpmFpso> Itpm_Fpso { get;set;}
        public DbSet<ItpmAllAsset> Itpm_AllAsset { get; set; }

        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        //    var configuration = new ConfigurationBuilder()
        //        .SetBasePath(Directory.GetCurrentDirectory())
        //        .AddJsonFile("appsettings.json")
        //        .Build();
        //    //var appsettting = configuration.GetRequiredSection(HCMLAppSetting.SectionName)
        //    //    .Get<HCMLAppSetting>();
        //    var connectionString = configuration
        //        .GetRequiredSection(AimsAppSetting.SectionName)
        //        .Get<AimsAppSetting>();
        //    optionsBuilder.UseSqlServer(connectionString.AIMSDBConnectionString);

           if (!optionsBuilder.IsConfigured)
           {
               //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
               //optionsBuilder.UseMySql("Server=localhost;port=3306;Database=aims;uid=sa;pwd=aman");
               //optionsBuilder.UseSqlServer("Server=sims-dev.database.windows.net;Database=aims;uid=simsadmin;pwd=Major2234");
               //optionsBuilder.UseSqlServer("Server=IDXSVRSQL01;Database=aimsdev;uid=sa_admin;pwd=Jakarta@12345"); 
               //optionsBuilder.UseSqlServer("Server=localhost;Database=aimsdev;uid=sa;pwd=Jakarta@12345");
               //optionsBuilder.UseSqlServer("Server=DESKTOP-0FJEO4V\\SQLEXPRESS01;Database=aims;uid=sa;pwd=del123");
               optionsBuilder.UseSqlServer("Server=127.0.0.1,1433;Database=aims;User Id=sa;Password=MySimpleTestPassword123;TrustServerCertificate=True;");
            //    throw new Exception("No ConnectionString is configured.");
           }

        //    optionsBuilder.UseLoggerFactory(new SerilogLoggerFactory(Log.Logger));
        }

        public DbSet<UserManual> UserManuals { get; set; }
        #region platform


        /// <summary>
        /// PLATFORM
        /// </summary>
        //public DbSet<Area> Areas { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<DesignWaterDepth> Platform_WaterDepths { get; set; }
        public DbSet<DesignWaveRecord> Platform_WaveRecords { get; set; }
        public DbSet<DesignWindRecord> Platform_WindRecords { get; set; }
        public DbSet<DesignSeismicData> Platform_SeismicDatas { get; set; }
        public DbSet<CurrentData> Platform_CurrentDatas { get; set; }
        public DbSet<PileCapacityData> Platform_PileCapacityDatas { get; set; }
        public DbSet<CorrosionAllowanceData> Platform_CorrosionAllowanceDatas { get; set; }
        public DbSet<MarineGrowthData> Platform_MarineGrowthDatas { get; set; }

        /// <summary>
        /// INSPECTION
        /// </summary>
        public DbSet<InspectionData> Platform_InspectionDatas { get; set; }
        public DbSet<InspectionDataMarineGrowth> Platform_InspectionDataMarineGrowths { get; set; }
        public DbSet<InspectionDataAnodeSurvey> Platform_InspectionDataAnodeSuveries { get; set; }
        public DbSet<InspectionDataCathodicProtection> Platform_InspectionDataCathodicProtections { get; set; }
        public DbSet<InspectionDataScourSurvey> Platform_InspectionDataScourSurveys { get; set; }
        public DbSet<InspectionDataWallThicknes> Platform_InspectionDataWallThicknes { get; set; }

        //public DbSet<InspectionDataWallThicknes> InspectionDataWallThicknes { get; set; }

        //public DbSet<ConsequenceOfFailure> ConsequenceOfFailures { get;set;}
        public DbSet<CurrencyData> Platform_CurrencyDatas { get; set; }

        public DbSet<PlatformDependency> Platform_Dependencies { get; set; }


        // Structure Analysis Result
        public DbSet<PileCapacityAnalysis> Platform_PileCapacityAnalyses { get; set; }
        public DbSet<PlatformWeightChange> Platform_WeightChanges { get; set; }
        public DbSet<WaveInDeck> Platform_WaveInDecks { get; set; }
        public DbSet<FatiqueLifeAnalysis> Platform_FatiqueLifeAnalysis { get; set; }


        // Assesment
        public DbSet<AssessmentRun> Platform_RBIAssesmentRuns { get; set; }
        public DbSet<AssesmentData> Platform_RBIAssesments { get; set; }
        public DbSet<AssesmentDataDetail> Platform_RBIAssesmentDetails { get; set; }
        public DbSet<AssesmentDataInspectionDetail> Platform_RBIAssesmentInspectionDetails { get; set; }


        public DbSet<PlatformScoreWeight> Platform_ScoreWeights { get; set; }

        public DbSet<RBIAssesmentScore> Platform_RBIAssesmentScores { get; set; }


        public DbSet<ReportFile> Platform_ReportFiles { get; set; }
        public DbSet<AnomalyRegister> Platform_AnomalyRegisters { get; set; }


        public DbSet<PlatformMethodology> Platform_Methodologies { get; set; }




        #endregion

        #region crane

        public DbSet<HCML.Structure.Models.Crane> Cranes { get; set; }
        
        public DbSet<CraneCriticalComponentInspection> CraneComponentInspections { get; set; }
        public DbSet<CraneReportFile> Crane_ReportFiles { get; set; }
        
        public DbSet<CraneMethodology> Crane_Methodologies { get; set; }
        
        public DbSet<CraneMethodologyScore> Crane_MethodologyScores { get; set; }
        public DbSet<CraneRbiRun> Crane_RbiRuns { get;set;}
        public DbSet<CraneRbiResult> Crane_RbiResults { get; set; }
        public DbSet<CraneRbiResultInspectionDetails> Crane_RbiResultInspectionDetails { get;set;}

        #endregion
        

        #region PipingFFS
        public DbSet<PipingFFS> Piping_FFS { get; set; }
        #endregion


        #region PVFFS
        public DbSet<PVFFS> PV_FFS { get; set; }
        #endregion



        
        #region pipelineFFS
        public DbSet<HCML.Pipeline.Models.PipelineFFS> Pipeline_FFS { get; set; }

        #endregion

        private void MapAuditedColumn(string user)
        {
            var modifiedEntries = ChangeTracker.Entries<IAudited>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (EntityEntry entry in modifiedEntries)
            {
                var entityType = entry.Context.Model.FindEntityType(entry.Entity.GetType());

                var modifiedProperty = entityType.FindProperty("ModifiedOn");
                var createdProperty = entityType.FindProperty("CreatedOn");

                var modifiedByProperty = entityType.FindProperty("ModifiedBy");
                var createdPByroperty = entityType.FindProperty("CreatedBy");

                if (entry.State == EntityState.Modified)
                {
                    entry.Property("ModifiedOn").CurrentValue = DateTime.Now;
                    entry.Property("ModifiedBy").CurrentValue = user;
                    entry.Property("CreatedOn").IsModified = false;
                    entry.Property("CreatedBy").IsModified = false;
                }

                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedOn").CurrentValue = DateTime.Now;
                    entry.Property("CreatedBy").CurrentValue = user;
                }
            }
            var curr = Platform_CurrencyDatas.FirstOrDefault();
            if (curr != null)
            {
                curr.ModifiedOn = DateTime.Now;
                curr.ModifiedBy = user;
            }
            else
            {
                Platform_CurrencyDatas.Add(new CurrencyData() { CreatedBy = user, CreatedOn = DateTime.Now, ModifiedBy = user, ModifiedOn = DateTime.Now });
            }
        }
        public int SaveChanges(string user)
        {
            MapAuditedColumn(user);
            return base.SaveChanges();
        }

        public Task<int> SaveChangesAsync(string user)
        {
            MapAuditedColumn(user);
            return base.SaveChangesAsync();
        }
    }
}
