var ReportCategories = /** @class */ (function () {
    function ReportCategories() {
    }
    ReportCategories.DesignDocument = "DesignDocument";
    ReportCategories.InspectionReport = "InspectionReport";
    ReportCategories.StructuralAssessmentDocument = "StructuralAssessmentDocument";
    ReportCategories.Drawing = "Drawing";
    ReportCategories.Misc = "Misc";
    return ReportCategories;
}());
function mapCoordinates(data) {
    console.log('mapCoordinates for :' + data);
    $(".initialValue, .finalValue").remove();
    $.each(data, function (idx, value) {
        console.log(value);
        var initTemplate = "<strong class='initialValue' data-toggle='tooltip' data-placement='right'  title='" + value.platformNames + "'>" + value.totalPl + "</strong>", finalTemplate = "<h3 class='finalValue bold'>Final</h3>";
        // data-coords format in HTML is 'lof_cof'
        var initialSlug = "[data-coords='" + value.lof + "_" + value.cof + "']", finalSlug = "[data-coords='" + value.lof + "_" + value.cof + "']";
        // Place initial
        //  $("td" + initialSlug).addClass('cell-bold');
        $("td" + initialSlug).html(initTemplate);
        // Place Final
        // $("td" + finalSlug).html(finalTemplate);
    });
}
function mapMatrix(value) {
    console.log('mapMatrix for :' + value.cof + ',' + value.lof);
    var initTemplate = "<strong class='initialValue'>" + value.totalPl + "</strong>", finalTemplate = "<h3 class='finalValue'>Final</h3>";
    // data-coords format in HTML is 'lof_cof' (e.g. '1_E' means LOF=1, COF=E)
    var initialSlug = "[data-coords='" + value.cof + "_" + value.lof + "']", finalSlug = "[data-coords='" + value.cof + "_" + value.lof + "']";
    $("table#risk td").each(function (e) {
        $(this).removeClass(' cell-bold');
    });
    $("table#interval td").each(function (e) {
        $(this).removeClass(' cell-bold');
    });
    // Place coordinates
    $("table#risk td" + initialSlug).addClass(' cell-bold');
    $("table#interval td" + initialSlug).addClass(' cell-bold');
}
function mapMatrixTableId(value, tableId) {
    console.log('mapMatrix Table ' + tableId + 'for :' + value.cof + ',' + value.lof);
    var initTemplate = "<a href=" + value.url + " class='dashboard-link' target='_blank'>" + value.totalPl + "</a>", finalTemplate = "<h3 class='finalValue'>Final</h3>";
    var initialSlug = "[data-coords= '" + value.cof + "_" + value.lof + "']", finalSlug = "[data-coords= '" + value.cof + "_" + value.lof + "']";
    $("table#risk td").each(function (e) {
        $(this).removeClass(' cell-bold');
    });
    // Place coordinates
    $("table#" + tableId + " td" + initialSlug).html(initTemplate);
    $("table#" + tableId + " td" + initialSlug).addClass(' cell-bold');
}
function loadCraneMatrix(assesmentId) {
    $.ajax({
        url: '/crane/matrixdata?assesmentid=' + assesmentId,
        method: 'GET',
        success: function (d) {
            var data = { cof: d.cof, lof: d.lof, totalPl: d.totalPl, platformNames: d.platformNames };
            mapMatrix(data);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
}
function loadMatrix(assesmentId) {
    $.ajax({
        url: '/assesment/matrixdata?assesmentid=' + assesmentId,
        method: 'GET',
        success: function (d) {
            mapMatrix({ cof: d.cof, lof: d.lof, totalPl: d.totalPl, platformNames: d.platformNames });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
}
$('#modal-marinegrowth').on('shown.bs.modal', function (event) {
});
function loadAnomalies(platformid, isedit) {
    _platformid = platformid;
    _isedit = isedit;
    $.ajax({
        url: '/anomalyregisters/platformanomalies',
        data: {
            platformid: platformid,
            isedit: _isedit
        },
        method: 'GET',
        success: function (d) {
            $("div#platformAnomalies").html('');
            $("div#platformAnomalies").html(d);
        },
        error: function (msg) {
            console.log(msg);
        }
    });
}
function loadRBIAssesment(platformid) {
    _platformid = platformid;
    console.log('assesment');
    $('#rbiAssesments').html('');
    $.ajax({
        url: '/assesment/list',
        data: {
            platformId: platformid
        },
        method: 'GET',
        success: function (d) {
            $('#rbiAssesments').append('<option></option>');
            var activeId = null;
            var firstId = null;
            $.each(d, function (k, data) {
                var opt = "<option value='" + data.assesmentDataID + "'";
                if (data.isActive) {
                    opt += " selected";
                    activeId = data.assesmentDataID;
                }
                opt += ">" + data.title + (data.isActive ? " (Active)" : "") + "</option>";
                $('#rbiAssesments').append(opt);
                if (firstId === null)
                    firstId = data.assesmentDataID;
            });
            // Auto-select active (or first) assessment and trigger load
            var selectedId = activeId !== null ? activeId : firstId;
            if (selectedId !== null) {
                $('#rbiAssesments').val(selectedId);
                $('#rbiAssesments').trigger('change');
            }
        },
        error: function (msg) {
            console.log(msg);
        }
    });
}
function reLoadDesignData(platformId, isedit) {
    $('table#MarineGrowthData tbody').html('');
    //$('table#CorrosionAllowance tbody').html('');
    //$('table#waterdepthtable tbody').html('');
    //$('table#waveRecord tbody').html('');
    $('table#seismicData tbody').html('');
    //$('table#pileCapacity tbody').html('');
    loadDesignData(platformId, isedit);
}
var err = [""];
var notifMsg = [];
var _platformid = 0;
var _inspectiondataid = 0;
var _isedit = false;
function renderDelete(url, editurl) {
    var str = "<td><span class='btn-inline'><button class='btn btn-danger hapus' type='button'  data-url='" + url +
        "'>Delete</button> ";
    if (editurl) {
        str += "<button class='btn btn-default popup' type = 'button'  data-url='" + editurl + "' > Edit </button>";
    }
    str += "</span></td>";
    return str;
}
function renderEdit(url) {
    return "<td><button class='btn btn-default popup' type='button'  data-url='" + url + "'>Edit</button></td>";
}
function ErrorNotification(notifMessage) {
    notifMsg.push(notifMessage);
    $('#dropdown-notif').html("<i class='fa fa-bell-o'></i><span>" + notifMsg.length + '</span>');
    $('#notif-list').append('<li> ' + notifMessage + ' </li>');
}
function loadDesignData(platformId, isEdit) {
    _platformid = platformId;
    _isedit = isEdit;
    $.ajax({
        method: 'GET',
        url: '/DesignData/MarineGrowthData?platformId=' + platformId,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.level + '</td><td>' + data.elevation + '</td><td>' + data.thickness + '</td>';
                if (isEdit) {
                    rows += renderDelete('/designdata/DeleteMarineGrowth?id=' + data.id, '/MarineGrowthData/Edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += '</tr > ';
                $('table#MarineGrowthData tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/DesignData/CorrosionAllowance?platformid=' + platformId,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.elevation + '</td><td>' + data.corrosionAllowance + '</td>';
                if (isEdit) {
                    rows += renderDelete('/designdata/DeleteCorrosionAllowance?id=' + data.id, '/corrosionallowancedata/edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += '</tr > ';
                $('table#CorrosionAllowance tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/DesignData/WaterDepth?platformid=' + platformId,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.description + '</td><td>' + data.year5 + '</td><td>' + data.year10 + '</td><td>' + data.year100 + '</td><td>' + data.year1000 + '</td>';
                if (isEdit) {
                    rows += renderDelete('/designdata/DeleteWaterDepth?id=' + data.id, null); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += '</tr> ';
                //$('table#waterdepthtable tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/DesignData/WaveRecord?platformid=' + platformId,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.description + '</td><td>' + data.year5 + '</td><td>' + data.year10 + '</td><td>' + data.year100 + '</td><td>' + data.year1000 + '</td>';
                if (isEdit) {
                    rows += renderDelete('/designdata/DeleteWaveRecord?id=' + data.id, null); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //   rows += "<td></td>";
                }
                rows += '</tr> ';
                //$('table#waveRecord tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/DesignData/SeismicData?platformid=' + platformId,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.condition + '</td><td>' + data.pga + '</td>';
                if (isEdit) {
                    rows += renderDelete('/designdata/DeleteSeismicData?id=' + data.id, '/SeismicData/Edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += '</tr> ';
                $('table#seismicData tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/DesignData/PileCapacity?platformid=' + platformId,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.description + '</td><td>' + data.depth + '</td><td>' + data.ultimatePileCapacity + '</td>';
                if (isEdit) {
                    rows += renderDelete('/designdata/DeletePileCapacity?id=' + data.id, '/pilecapacitydata/edit?id=' + data.id);
                }
                else {
                    //rows += "<td></td>";
                }
                rows += '</tr> ';
                $('table#pileCapacity tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
}
function reLoadInspectionData(platformId, isedit) {
    $('table#inspectionMarineGrowth tbody').html('');
    $('table#inspectionCathodicProtection tbody').html('');
    $('table#inspectionAnodeSurvey tbody').html('');
    $('table#inspectionWallThickness tbody').html('');
    $('table#inspectionMarineGrowthRatios tbody').html('');
    $('table#inspectionScourSurvey tbody').html('');
    // $('table#pileCapacity tbody').html('');
    loadInspectionData(platformId, isedit);
}
function loadInspectionYear(platformid) {
    _platformid = platformid;
    console.log('insp');
    $('#inspectionDataOpts').html('');
    $.ajax({
        url: '/inspectiondata/list',
        data: {
            platformId: platformid
        },
        method: 'GET',
        success: function (d) {
            $('#inspectionDataOpts').append('<option></option>');
            $.each(d, function (k, data) {
                var opt = "<option value='" + data.inspectionDataID + "'>";
                if (data.isActive) {
                    opt += data.inspectionYear + " (Active) </option>";
                }
                else {
                    opt += data.inspectionYear + "</option>";
                }
                $('#inspectionDataOpts').append(opt);
            });
        },
        error: function (msg) {
            console.log(msg);
        }
    });
}
function loadInspectionData(inspectionDataID, isEdit) {
    _inspectiondataid = inspectionDataID;
    _isedit = isEdit;
    $.ajax({
        method: 'GET',
        url: '/InspectionData/Details?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $("#InspectionLevel").val(d.inspectionLevel);
            $("#InspectionYear").val(d.inspectionYear);
            $("#numofmechanicaldamage").val(d.numOfMechanicalDamage);
            $("#numoffloodedmembers").val(d.numOfFloodedMembers);
            $("#numofcrackdamage").val(d.numOfCrack);
            $("#txtMechDamage").val(d.mechanicalDamage);
            $("#txtFloodMembers").val(d.floodedMembers);
            $("#txtCrackDamage").val(d.crack);
            $("#inspectionRemarks").html(d.inspectionRemarks);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/MarineGrowth?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.elevation + '</td><td>' + data.oC3 + '</td><td>' + data.oC6 + '</td><td>' + data.oC9 + '</td><td>' + data.oC12 + '</td><td>' + data.averageActual + '</td><td>' + data.allowableLevel + '</td>';
                if (isEdit) {
                    rows += renderDelete('/inspectiondata/DeleteMarineGrowth?id=' + data.id, '/InspectionDataMarineGrowth/edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#inspectionMarineGrowth tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.statusText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/MarineGrowthRatio?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.level + '</td><td>' + data.avgActual + '</td><td>' + data.allowable + '</td><td>' + data.ratioActualAllow + '</td>';
                rows += "</tr>";
                $('table#inspectionMarineGrowthRatios tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/CathodicProtection?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.componentId + '</td><td>' + data.location + '</td><td>' + data.rpReadingMin + '</td><td>' + data.rpReadingMax + '</td><td>' + data.avgReading + '</td>';
                if (isEdit) {
                    rows += renderDelete('/inspectiondata/DeleteCathodicProtection?id=' + data.id, '/InspectionDataCathodicProtection/Edit?id=' + data.id);
                    //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#inspectionCathodicProtection tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/CathodicProtectionAvg?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $("#avgCathodicProtection").html(d.avg);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/AnodeSurvey?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.componentId + '</td><td>' + data.location + '</td><td>' + data.condition + '</td><td>' + data.percentDepletion + '</td>';
                if (isEdit) {
                    rows += renderDelete('/inspectiondata/DeleteAnodeSurvey?id=' + data.id, '/InspectionDataAnodeSurvey/Edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#inspectionAnodeSurvey tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/AnodeSurveyAvg?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $("#avgAnodeSurvey").html(d.avg);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/ScourSurvey?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.leg + '</td><td>' + data.depth + '</td>';
                if (isEdit) {
                    rows += renderDelete('/inspectiondata/DeleteScourSurvey?id=' + data.id, '/inspectiondatascoursurvey/edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#inspectionScourSurvey tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/ScourSurveyMax?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $("#maxScourSurvey").html(d.max);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/WallThickness?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.componentId + '</td><td>' + data.location + '</td><td>' + data.measurement + '</td><td>' + data.position + '</td><td>' + data.nominal + '</td><td>' + data.ratioMeasurementNominal + '</td>';
                if (isEdit) {
                    rows += renderDelete('/inspectiondata/DeleteWallThickness?id=' + data.id, '/inspectiondatawallthicknes/edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#inspectionWallThickness tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/InspectionData/WallThicknessMin?inspectiondataId=' + inspectionDataID,
        success: function (d) {
            $("#minWallThickness").html(d.min);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
}
function reLoadConsequenceData(platformId, isEdit) {
    $('table#platformDependencies tbody').html('');
    _platformid = platformId;
    _isedit = isEdit;
    $.ajax({
        method: 'GET',
        url: '/Consequence/PlatformDependecy?platformId=' + _platformid,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.platformName + '</td><td>' + data.oilProduction + '</td><td>' + data.gasProduction + '</td>';
                if (isEdit) {
                    rows += renderDelete('/Consequence/DeletePlatformDependency?id=' + data.id, null); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#platformDependencies tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
}
function reLoadReportFiles(platformId, isEdit) {
    _platformid = platformId;
    _isedit = isEdit;
    $('table#tbDesignReport tbody').html('');
    $('table#tbInspectionReport tbody').html('');
    $('table#tbStructuralReport tbody').html('');
    $('table#tbDrawingReport tbody').html('');
    $('table#tbMiscReport tbody').html('');
    $.ajax({
        url: '/ReportFiles/GetReports?platformid=' + platformId,
        method: 'GET',
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.title + '</td><td>' + data.year + '</td>';
                rows += "<td><a href='/ReportFiles/Download?id=" + data.id + "'>Download</a></td>";
                if (_isedit) {
                    rows += renderDelete('/ReportFiles/DeleteFile?id=' + data.id, null);
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                if (data.reportCategory === ReportCategories.DesignDocument) {
                    $('table#tbDesignReport tbody').append(rows);
                }
                else if (data.reportCategory === ReportCategories.InspectionReport) {
                    $('table#tbInspectionReport tbody').append(rows);
                }
                else if (data.reportCategory === ReportCategories.StructuralAssessmentDocument) {
                    $('table#tbStructuralReport tbody').append(rows);
                }
                else if (data.reportCategory === ReportCategories.Drawing) {
                    $('table#tbDrawingReport tbody').append(rows);
                }
                else if (data.reportCategory === ReportCategories.Misc) {
                    $('table#tbMiscReport tbody').append(rows);
                }
            });
            console.log(d);
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
}
function reLoadStructureData(platformid, isedit) {
    _platformid = platformid;
    _isedit = isedit;
    $('table#pileCapacityAnalysis tbody').html('');
    $('table#fatiqueLife tbody').html('');
    $('table#platformWeightChange tbody').html('');
    $('table#waveInDeck tbody').html('');
    $('table#lifeExtension tbody').html('');
    $.ajax({
        method: 'GET',
        url: '/StructureAnalysis/PileCapacityAnalysis?platformId=' + _platformid,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.leg + '</td><td>' + data.pilePenetration + '</td><td>' + data.designCapacity + '</td><td>' + data.totalImposedLoad + '</td><td>' + data.safetyFactor + '</td>';
                if (_isedit) {
                    rows += renderDelete('/StructureAnalysis/DeletePileCapacityAnalysis?id=' + data.id, '/PileCapacityAnalysis/Edit?id=' + data.id);
                    //rows += renderEdit('/PileCapacityAnalysis/Edit?id=' + data.id);
                    //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //   rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#pileCapacityAnalysis tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/StructureAnalysis/FatiqueLifeAnalysis?platformId=' + _platformid,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.jointID + '</td><td>' + data.member + '</td><td>' + data.memberType + '</td><td>' + data.location + '</td><td>' + data.actualYears + '</td><td>' + data.targetYears + '</td>';
                if (_isedit) {
                    rows += renderDelete('/StructureAnalysis/DeleteFatiqueLifeAnalysis?id=' + data.id, '/FatiqueLifeAnalysis/Edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#fatiqueLife tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/StructureAnalysis/PlatformWeightChange?platformId=' + _platformid,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.year + '</td><td>' + data.description + '</td><td>' + data.weight + '</td>';
                if (_isedit) {
                    rows += renderDelete('/StructureAnalysis/DeletePlatformWeightChange?id=' + data.id, '/PlatformWeightChange/Edit?id=' + data.id); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                }
                else {
                    //rows += "<td></td>";
                }
                rows += "</tr>";
                $('table#platformWeightChange tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/StructureAnalysis/WaveInDeck?platformId=' + _platformid,
        success: function (d) {
            $.each(d, function (key, data) {
                var rows = '<tr><td>' + data.description + '</td><td>' + data.year1 + '</td><td>' + data.year10 + '</td><td>' + data.year100 + '</td><td>' + data.year1000 + '</td>';
                rows += "</tr>";
                $('table#waveInDeck tbody').append(rows);
            });
        },
        error: function (msg) {
            alert(msg.responseText);
        }
    });
    $.ajax({
        method: 'GET',
        url: '/StructureAnalysis/LifeExtension?platformId=' + _platformid,
        success: function (d) {
            var r = '<tr><td> Year Build</td>' +
                '<td><label>' + d.yearDesign + '</label></td></tr>';
            r += '<tr><td>Design Life (years)</td>' +
                '<td><label>' + d.designLife + '</label></td></tr>';
            r += '<tr><td>Design Life to</td>' +
                '<td><label>' + d.designLifeTo + '</label></td></tr>';
            r += '<tr><td>Extended Life (years)</td>' +
                '<td><label>' + d.extendedLife + '</label></td></tr>';
            r += '<tr><td>Years SLE/requalification</td>' +
                '<td><label>' + d.yearSLERequalification + '</label></td></tr>';
            r += '<tr><td>Extended Life to</td>' +
                '<td><label>' + d.extendedLifeTo + '</label></td></tr>';
            $('table#lifeExtension tbody').append(r);
        },
        error: function (msg) { }
    });
}
