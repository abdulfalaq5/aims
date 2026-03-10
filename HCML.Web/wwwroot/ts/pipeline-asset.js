var PipelineAsset = /** @class */ (function () {
    function PipelineAsset() {
    }
    PipelineAsset.prototype.renderDelete = function (url, editurl, boxtitle) {
        var str = "<td><span class='btn-inline'><button class='btn btn-danger hapus' type='button'  data-url='" + url +
            "'>Delete</button> ";
        if (editurl) {
            str += "<button class='btn btn-default popup' type='button'  data-url='" + editurl + "' data-title='" + boxtitle + "' > Edit </button>";
        }
        str += "</span></td>";
        return str;
    };
    PipelineAsset.prototype.renderEdit = function (url) {
        return "<td><button class='btn btn-default popup' type='button'  data-url='" + url + "'>Edit</button></td>";
    };
    PipelineAsset.prototype.LoadHcmlReports = function (isEdit) {
        $("table#tbreports tbody").html('');
        $.ajax({
            method: 'GET',
            url: '/Report/GetReports',
            success: function (d) {
                $.each(d, function (key, data) {
                    var rows = '<tr><td><a href="/Report/Download/' + data.id + '">' + data.title + '</a></td><td>' + data.remarks + '</td>';
                    if (isEdit) {
                        rows += PipelineAsset.prototype.renderDelete('/Report/Delete/' + data.id, '/Report/Edit/' + data.id, "Edit Document");
                    }
                    else {
                        rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#tbreports tbody').append(rows);
                });
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
    };
    PipelineAsset.prototype.LoadPipelineSections = function (pipelineId) {
        $.ajax({
            url: '/Pipeline/GetSections/' + pipelineId,
            type: 'GET',
            error: function (d) {
                console.log(d);
                alert(d.responseText);
            },
            success: function (msg) {
                $("#pipesections").html(msg);
            }
        });
    };
    PipelineAsset.prototype.LoadRbiResult = function (itemid) {
        $.ajax({
            url: '/riskcalculator/pipelineresult?itemid=' + itemid,
            method: 'GET',
            success: function (d) {
                $('#pipelineRbiRun').html(d);
                //loadMatrix(val);
            },
            error: function (msg) {
                console.log(msg);
                //alert(msg.statusText);
            }
        });
    };
    PipelineAsset.prototype.LoadRbiRuns = function (pipelineId) {
        $.ajax({
            url: '/pipeline/rbiruns/' + pipelineId,
            type: 'GET',
            error: function (d) {
                console.log(d);
                alert(d.responseText);
            },
            success: function (msg) {
                $('#pipelineRbiRuns').html('');
                $.each(msg, function (k, val) {
                    console.log('data-->' + val);
                    var opt = "<option value='" + val.id + "'>";
                    if (val.isActive) {
                        opt += val.pipelineRbiRun.title + " (Active) </option>";
                    }
                    else {
                        opt += val.pipelineRbiRun.title + "</option>";
                    }
                    //opt += val.pipelineRbiRun.title + "</option>";
                    $('#pipelineRbiRuns').append(opt);
                });
            }
        });
    };
    PipelineAsset.prototype.LoadSectionConditionData = function (sectionid, isEdit) {
        $('table#damageHistories tbody').html('');
        $('table#freeSpans tbody').html('');
        $('table#marineGrowths tbody').html('');
        $('table#cathodicProtections tbody').html('');
        $('div#rlcal').html('');
        $.ajax({
            method: 'GET',
            url: '/DamageHistories/GetData?sectionId=' + sectionid,
            success: function (d) {
                $.each(d, function (key, data) {
                    var rows = '<tr><td>' + data.kp + '</td><td>' + data.dent + '</td><td>' + data.dentDiameter + '</td>';
                    if (isEdit) {
                        rows += PipelineAsset.prototype.renderDelete('/DamageHistories/Remove/' + data.damageHistoryID, '/DamageHistories/Edit/' + data.damageHistoryID, 'Edit Damage History'); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                    }
                    else {
                        //rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#damageHistories tbody').append(rows);
                });
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
        $.ajax({
            method: 'GET',
            url: '/FreeSpans/GetData?sectionId=' + sectionid,
            success: function (d) {
                $.each(d, function (key, data) {
                    var rows = '<tr><td>' + data.kp + '</td><td>' + data.spanLength + '</td><td>' + data.allowableSpan + '</td><td>' + data.lengthSpan + '</td>';
                    if (isEdit) {
                        rows += PipelineAsset.prototype.renderDelete('/FreeSpans/Remove/' + data.freeSpanID, '/FreeSpans/Edit/' + data.freeSpanID, 'Edit Free Span'); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                    }
                    else {
                        //rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#freeSpans tbody').append(rows);
                });
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
        $.ajax({
            method: 'GET',
            url: '/PipelineMarineGrowth/GetData?sectionId=' + sectionid,
            success: function (d) {
                $.each(d, function (key, data) {
                    var rows = '<tr><td>' + data.waterDepth + '</td><td>' + data.actualThickness + '</td><td>' + data.allowableThickness + '</td><td>' + data.rationMeasuredAllowable + '</td>';
                    if (isEdit) {
                        rows += PipelineAsset.prototype.renderDelete('/PipelineMarineGrowth/Remove/' + data.marineGrowthID, '/PipelineMarineGrowth/Edit/' + data.marineGrowthID, 'Edit Marine Growth '); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                    }
                    else {
                        //rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#marineGrowths tbody').append(rows);
                });
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
        $.ajax({
            method: 'GET',
            url: '/PipelineCathodicProtection/GetData?sectionId=' + sectionid,
            success: function (d) {
                $.each(d, function (key, data) {
                    var rows = '<tr><td>' + data.kp + '</td><td>' + data.potential + '</td>';
                    if (isEdit) {
                        rows += PipelineAsset.prototype.renderDelete('/PipelineCathodicProtection/Remove/' + data.cathodicProtectionID, '/PipelineCathodicProtection/Edit/' + data.cathodicProtectionID, 'Edit Cathodic Protection'); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                    }
                    else {
                        //rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#cathodicProtections tbody').append(rows);
                });
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
        $.ajax({
            method: 'GET',
            url: '/PipelineSectionsRL/Details?pipelinesectionId=' + sectionid,
            success: function (d) {
                $('div#rlcal').append(d);
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
    };
    return PipelineAsset;
}());
