var WorkPack = /** @class */ (function () {
    function WorkPack() {
    }
    WorkPack.prototype.RenderOpt = function () {
    };
    WorkPack.prototype.ResetView = function () {
        $("#EquipmentId").html('');
        $("#InspectionScope").html('');
    };
    WorkPack.prototype.ResetInspection = function () {
        $("#InspectionScope").html('');
    };
    WorkPack.prototype.PlatformRbi = function () {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/Assesment/ActiveAssesment',
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $("#EquipmentId").append('<option value=' + data.equipmentId + '>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionLevel + '>' + dat.year + ' - ' + dat.inspectionLevel + '</option>');
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }
        });
    };
    WorkPack.prototype.PlatformInspection = function (equipmentId) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/Assesment/ActiveAssesmentForPlatform',
            data: { equipmentid: equipmentId },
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
        });
    };
    WorkPack.prototype.PlatformActivities = function (level) {
        $.ajax({
            method: 'GET',
            url: '/Assesment/InspectionLevel',
            data: { level: level },
            success: function (d) {
                console.log(d);
                $('#inspectionlevels').html(d);
            },
            error: function (x) {
                console.error(x);
            }
        });
    };
    WorkPack.prototype.PipelineRbi = function () {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/Pipeline/ActiveAssesment',
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $("#EquipmentId").append('<option value=' + data.equipmentId + '>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope + '>' + dat.year + '-' + dat.inspectionScope + ' - ' + dat.inspectionMethod + '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }
        });
    };
    WorkPack.prototype.PipelineInspection = function (equipmentid) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/Pipeline/ActiveAssesmentForPipeline',
            data: { equipmentId: equipmentid },
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    //$("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope + '>' + dat.year + '-' + dat.inspectionScope + ' - ' + dat.inspectionMethod + '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }
        });
    };
    WorkPack.prototype.PipelineActivities = function (inspectionScope) {
        console.log('load pipeline activies');
    };
    WorkPack.prototype.CraneRbi = function () {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/Crane/ActiveAssesment',
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    $("#EquipmentId").append('<option value=' + data.equipmentId + '>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope + '>' + dat.inspectionScope + '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }
        });
    };
    WorkPack.prototype.CraneInspection = function (equipmentid) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/Crane/ActiveAssesmentForCrane',
            data: { equipmentId: equipmentid },
            success: function (d) {
                console.log(d);
                $.each(d, function (key, data) {
                    //$("#EquipmentId").append('<option value=' + data.equipmentId +'>' + data.name + '</option>');
                    $.each(data.gp, function (key, dat) {
                        $("#InspectionScope").append('<option value=' + dat.inspectionScope + '>' + dat.inspectionScope + '</option>');
                        console.log(dat);
                    });
                });
            },
            error: function (x) {
                console.error(x);
            }
        });
    };
    WorkPack.prototype.MechanicalRbi = function () {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/MechanicalComponents/ActiveComponent',
            success: function (d) {
                var e = document.getElementById('EquipmentId');
                var emptyOpt = document.createElement("option");
                emptyOpt.value = '';
                emptyOpt.text = '';
                e.appendChild(emptyOpt);
                d.map(function (x) {
                    var c = document.createElement("option");
                    c.value = x.equipmentId;
                    c.text = x.identifier;
                    e.appendChild(c);
                });
                $('InstructionRemarks');
            }
        });
    };
    WorkPack.prototype.MechanicalInspection = function (equipmentId) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/MechanicalComponents/ActiveComponentId',
            data: { equipmentid: equipmentId },
            success: function (d) {
                console.log(d);
                var insp = d.inspectionAssessment.mitigationRecommendation; //+ '-' + d.inspectionAssessment.targetDate;
                //$("#InspectionScope").append('<option value="' + insp + '">' + insp + '</option>');
                var e = document.getElementById('InspectionScope');
                var emptyOpt = document.createElement("option");
                emptyOpt.value = insp;
                emptyOpt.text = insp;
                e.appendChild(emptyOpt);
                var remarks = document.getElementById('InstructionRemarks');
                remarks.innerHTML = d.inspectionAssessment.mitigationRecommendation;
                var t = document.querySelector('#TargetDate');
                t.value = d.inspectionAssessment.maxInspectionIntervalDateString;
                var start = document.querySelector('#StartDate');
                start.value = d.inspectionAssessment.inspectionStartDate;
            }
        });
    };
    WorkPack.prototype.PsvRbi = function () {
        this.ResetView();
        $.ajax({
            method: 'GET',
            url: '/PsvComponent/ActiveComponent',
            success: function (d) {
                var e = document.getElementById('EquipmentId');
                var emptyOpt = document.createElement("option");
                emptyOpt.value = '';
                emptyOpt.text = '';
                e.appendChild(emptyOpt);
                d.map(function (x) {
                    var c = document.createElement("option");
                    c.value = x.equipmentId;
                    c.text = x.funcLoc;
                    e.appendChild(c);
                });
            }
        });
    };
    WorkPack.prototype.PsvInspection = function (equipmentId) {
        this.ResetInspection();
        $.ajax({
            method: 'GET',
            url: '/PsvComponent/ActiveComponentId',
            data: { equipmentid: equipmentId },
            success: function (d) {
                var insp = d.calculation.mitigationRecommendation; //+ '-' + d.inspectionAssessment.targetDate;
                //$("#InspectionScope").append('<option value="' + insp + '">' + insp + '</option>');
                var e = document.getElementById('InspectionScope');
                var emptyOpt = document.createElement("option");
                emptyOpt.value = insp;
                emptyOpt.text = insp;
                e.appendChild(emptyOpt);
                var remarks = document.getElementById('InstructionRemarks');
                remarks.innerHTML = d.calculation.mitigationRecommendation;
                var t = document.querySelector('#TargetDate');
                t.value = d.calculation.targetDatePOFODString;
                //const start: HTMLInputElement = document.querySelector('#StartDate');
                //start.value = d.calculation.inspectionStartDate;
            }
        });
    };
    return WorkPack;
}());
