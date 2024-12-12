class WorkPack {
    constructor() { }
    RenderOpt() {

    }
    ResetView(){
        $("#EquipmentId").html('');
        $("#InspectionScope").html('');
    }
    ResetInspection() {
        $("#InspectionScope").html('');
    }
    PlatformRbi() {
        this.ResetView();
        $.ajax({
            method:'GET',
            url: '/Assesment/ActiveAssesment',
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');    
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionLevel+'>'+dat.year + ' - ' + dat.inspectionLevel+ '</option>');    
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }

        })
    }
    PlatformInspection(equipmentId: number) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/Assesment/ActiveAssesmentForPlatform',
            data: { equipmentid: equipmentId},
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionLevel + '>' + dat.year + ' - ' + dat.inspectionLevel + '</option>');
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }

        })
    }
    PlatformActivities(level: string){
        $.ajax({
            method:'GET',
            url: '/Assesment/InspectionLevel',
            data:{ level: level},
            success: function (d){
                console.log(d);
                $('#inspectionlevels').html(d);
            },
            error: function (x){
                console.error(x);
            }
        })
    }
    
    PipelineRbi(){
        this.ResetView();
        $.ajax({
            method:'GET',
            url: '/Pipeline/ActiveAssesment',
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope+'>'+dat.year +'-'+dat.inspectionScope+ ' - ' + dat.inspectionMethod+ '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }

        })
    }
    PipelineInspection(equipmentid: number) {
        this.ResetInspection();
        $.ajax({
            method:'GET',
            url: '/Pipeline/ActiveAssesmentForPipeline',
            data:{equipmentId:equipmentid},
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    //$("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope+'>'+dat.year +'-'+dat.inspectionScope+ ' - ' + dat.inspectionMethod+ '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }

        })
    }
    PipelineActivities(inspectionScope: string){
        console.log('load pipeline activies');
    }

    CraneRbi(){
        this.ResetView();
        $.ajax({
            method:'GET',
            url: '/Crane/ActiveAssesment',
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope+'>'+dat.inspectionScope+ '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }

        })
    }
    CraneInspection(equipmentid: number) {
        this.ResetInspection();
        $.ajax({
            method:'GET',
            url: '/Crane/ActiveAssesmentForCrane',
            data:{equipmentId:equipmentid},
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    //$("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope+'>'+dat.inspectionScope+ '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }

        })
    }
    MechanicalRbi() {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/MechanicalComponents/ActiveComponent',
            success: function (d:[]) {
                
                let e = document.getElementById('EquipmentId');
                let emptyOpt = document.createElement("option");
                emptyOpt.value = '';
                emptyOpt.text = '';
                e.appendChild(emptyOpt);

                d.map(function(x:any) {
                    var c = document.createElement("option");
                    c.value = x.equipmentId;
                    c.text = x.identifier;
                    e.appendChild(c);
                });

                $('InstructionRemarks')
            }
        })
    }

    MechanicalInspection(equipmentId: number) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/MechanicalComponents/ActiveComponentId',
            data: { equipmentid: equipmentId},
            success: function (d) {
                console.log(d);

                const insp = d.inspectionAssessment.mitigationRecommendation;//+ '-' + d.inspectionAssessment.targetDate;
                //$("#InspectionScope").append('<option value="' + insp + '">' + insp + '</option>');
                let e = document.getElementById('InspectionScope');
                let emptyOpt = document.createElement("option");
                emptyOpt.value = insp;
                emptyOpt.text = insp;
                e.appendChild(emptyOpt);
                let remarks = document.getElementById('InstructionRemarks');
                remarks.innerHTML = d.inspectionAssessment.mitigationRecommendation;
                
                let t: HTMLInputElement = document.querySelector('#TargetDate');
                t.value = d.inspectionAssessment.maxInspectionIntervalDateString;

                const start: HTMLInputElement = document.querySelector('#StartDate');
                start.value = d.inspectionAssessment.inspectionStartDate;
            }
        })
    }
    PsvRbi() {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/PsvComponent/ActiveComponent',
            success: function (d: []) {

                let e = document.getElementById('EquipmentId');
                let emptyOpt = document.createElement("option");
                emptyOpt.value = '';
                emptyOpt.text = '';
                e.appendChild(emptyOpt);

                d.map(function (x: any) {
                    var c = document.createElement("option");
                    c.value = x.equipmentId;
                    c.text = x.funcLoc;
                    e.appendChild(c);
                });

            }
        })
    }
    PsvInspection(equipmentId: number) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/PsvComponent/ActiveComponentId',
            data: { equipmentid: equipmentId },
            success: function (d) {

                const insp = d.calculation.mitigationRecommendation;//+ '-' + d.inspectionAssessment.targetDate;
                //$("#InspectionScope").append('<option value="' + insp + '">' + insp + '</option>');
                let e = document.getElementById('InspectionScope');
                let emptyOpt = document.createElement("option");
                emptyOpt.value = insp;
                emptyOpt.text = insp;
                e.appendChild(emptyOpt);
                let remarks = document.getElementById('InstructionRemarks');
                remarks.innerHTML = d.calculation.mitigationRecommendation;

                let t: HTMLInputElement = document.querySelector('#TargetDate');
                t.value = d.calculation.targetDatePOFODString;

                //const start: HTMLInputElement = document.querySelector('#StartDate');
                //start.value = d.calculation.inspectionStartDate;
            }
        })
    }


}