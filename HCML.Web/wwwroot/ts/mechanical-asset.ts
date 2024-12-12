import { ISimpliedSummary } from "./obj"

class MechanicalAsset {
    constructor() {
    }
    LoadRcmAssetMaintenanceTasks(assetID: number, isEdit: boolean) {
        $('table#maintenance-task tbody').html('');
        $.ajax({
            url: '/RcmAssetMaintenanceTasks/GetData',
            data: {
                rcmassetid:assetID
            },
            method: 'GET',
            success: function (d) {
                $.each(d, function (key, data) {
                    let rows = '<tr><td>' + data.pmTask + '</td><td>' + data.intervalReliabilityBased  + '</td>';
                    if (isEdit) {
                        rows += MechanicalAsset.prototype.renderDelete('/RcmAssetMaintenanceTasks/Delete/' + data.id, '/RcmAssetMaintenanceTasks/Edit/' + data.id);
                    } else {
                        //rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#maintenance-task tbody').append(rows);
                });
            },
            error: function (msg) {
                console.error(msg);
            }
        });
    }
    LoadComponentInspectionData(componentID: number) {
        $('#inspectionYear').html('');

        $.ajax({
            url: '/MechanicalComponentInspections/list',
            data: {
                componentid: componentID
            },
            method: 'GET',
            success: function (d) {
                $('#inspectionYear').append('<option></option>');
                $.each(d, function (k, data) {
                    let opt = "<option value='" + data.id + "'>";
                    if (data.isActive) {
                        opt += data.inspectionYear + " (Active) </option>";
                    } else {
                        opt += data.inspectionYear + "</option>";
                    }
                    console.log(opt);
                    $('#inspectionYear').append(opt);
                });
            },
            error: function (msg) {
                console.log(msg);
            }
        });


    }

    InspectionDataDetails(ID: number) {
        $('#componentInspections').html('');
        $.ajax({
            url: '/MechanicalComponentInspections/Details',
            data: {
                ID: ID
            },
            method: 'GET',
            success: function (data) {
                $('#componentInspections').html(data);
            },
            error: function (msg) {
                console.error(msg);
            }
        });
    }

    renderEdit(url: string, boxtitle: string) {
        return "<td><button class='btn btn-default popup' type='button'  data-url='" + url + "' data-title='" + boxtitle + "'>Edit</button></td>";
    }
    renderDelete(url: string, editurl: string) {
        var str = "<td><span class='btn-inline'><button class='btn btn-danger hapus' type='button'  data-url='" + url +
            "'>Delete</button> ";
        if (editurl) {
            str += "<button class='btn btn-default popup' type = 'button'  data-url='" + editurl + "' > Edit </button>";
        }
        str += "</span></td>";
        return str;
    }
    LoadCraneInspection(ID: number, isEdit: boolean) {
        $('table#componentInspections tbody').html('');
        $.ajax({
            method: 'GET',
            url: '/CraneComponentInspections/GetData?craneid=' + ID,
            success: function (d) {
                $.each(d, function (key, data) {
                    let rows = '<tr><td>' + data.componentName + '</td><td>' + data.wallThickness + '</td><td>' + data.condition + '</td><td>' + data.note + '</td>';
                    if (isEdit) {
                        rows += MechanicalAsset.prototype.renderEdit('/CraneComponentInspections/Edit/' + data.id, 'Component Inspection'); //"<td><button class='btn btn-danger deleteRow' type='button'  data-url='/DesignData/DeleteMarineGrowth/"+data.id+"'>Delete</button></td>";
                    } else {
                        //rows += "<td></td>";
                    }
                    rows += '</tr> ';
                    $('table#componentInspections tbody').append(rows);
                });
            },
            error: function (msg) {
                alert(msg.responseText);
            }
        });
    }

    LoadCraneRbiRuns(ID: number) {
        $('#rbiResults').html('');
        $.ajax({
            url: '/crane/resultlist',
            data: {
                craneid: ID
            },
            method: 'GET',
            success: function (d) {
                $('#rbiResults').append('<option></option>');

                $.each(d, function (k, data) {
                    var opt = "<option value='" + data.id + "'>";

                    if(data.isActive){
                        opt += data.title + " (Active) </option>";
                    }
                    else{
                        opt += data.title + "</option>";
                    }
                    //opt += data.title + "</option>";
                    $('#rbiResults').append(opt);
                });
            },
            error: function (msg) {
                console.log(msg);
            }
        });
    }
    reloadCraneReportFiles(craneId: number, isEdit: boolean){
        var _craneId = craneId;
        var _isedit= isEdit;

        $('table#tbReportFile tbody').html('');

        $.ajax({
            url:'/CraneReportFile/GetReports?craneid='+_craneId,
            method: 'GET',
            success: function (d){
                $.each(d, function (key, data) {
                    var rows = '<tr><td>' + data.title + '</td><td>' + data.year + '</td>';
                    rows += "<td><a href='/CraneReportFile/Download?id=" + data.id + "'>Download</a></td>";
                    if (_isedit) {
                        rows += MechanicalAsset.prototype.renderDelete('/CraneReportFile/DeleteFile?id=' + data.id,null);
                    } else {
                        //rows += "<td></td>";
                    }
                    rows += "</tr>";
                    $('table#tbReportFile tbody').append(rows);

                });
            }, error: function (msg){
                console.log(msg);
                alert(msg.responseText);
            }

        })
    }
    mapMatrixTableId(value: ISimpliedSummary, tableId: string) {

        console.log('mapMatrix Table ID:' + tableId + 'for :' + value.rank + ',' + value.totalAsset);

        const initTemplate = `<a href='${value.url+'&type=rbi'}' class='dashboard-link' target='_blank'>${value.totalAsset}</a>`;
        //"<a href=" + value.url + " class='dashboard-link' target='_blank'>" + value.totalAsset + "</a>";
            
        const initialSlug =            "[data-coords= '" + value.rank + "']";
        const planSlug = "[data-coords= '" + value.rank + "-plan']";
        const planTemplate =`<a href='${value.url+'&type=plandate'}' class='dashboard-link' target='_blank'> ${value.totalAssetPlanDate}</a>`; 
            //"<a href=" + value.url + " class='dashboard-link' target='_blank'>" + value.totalAssetPlanDate + "</a>";

        const planInspectionSlug = "[data-coords= '" + value.rank + "-plan-inspection']";
        const planInspectionTemplate = `<a href='${value.url+'&type=plandate-inspection'}' class='dashboard-link' target='_blank'>${value.totalAssetPlanDateWithInspection}</a>`;
        

        $("table#risk td").each(function (e) {
            $(this).removeClass(' cell-bold');
        });
        // Place coordinates
        $("table#" + tableId + " td" + initialSlug).html(initTemplate).addClass('');
        // $("table#" + tableId + " td" + initialSlug).addClass('');
        $("table#" + tableId + " td" + planSlug).html(planTemplate);
        $("table#" + tableId + " td" + planInspectionSlug).html(planInspectionTemplate);

    }

}