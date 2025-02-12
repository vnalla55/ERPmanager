function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $("#SearchText").keypress(function (event) {
        if (event.which == 13) {
            SearchWorkFlowApproval();
        }
    });

    gridLoadHideColumnWF();

});


function SearchWorkFlowApproval() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ApprovalRequestList").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchWorkFlowApproval() {
    $("#SearchText").val('');
    ClearAllFilters("ApprovalRequestList");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}




$(document).on("change", "#columname", function (e) {
    var grid = $("#ApprovalRequestList").data("kendoGrid");
    var ColumnName = $("#columname").val();
    if (findValueInArray("Approval Type", ColumnName)) {
        grid.showColumn("ApprovalType");
    }
    else {
        grid.hideColumn("ApprovalType");
    }
    if (findValueInArray("No", ColumnName)) {
        grid.showColumn("No");
    }
    else {
        grid.hideColumn("No");
    }
    if (findValueInArray("Create Date", ColumnName)) {
        grid.showColumn("CreateDate");
    }
    else {
        grid.hideColumn("CreateDate");
    }
    if (findValueInArray("Request By", ColumnName)) {
        grid.showColumn("RequestBy");
    }
    else {
        grid.hideColumn("RequestBy");
    }
    
});




function ApprovalTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ApprovalRequest/ApprovalTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function gridLoadHideColumnWF() {
    var gridName = "ApprovalRequestList";
    var _url = '/Common/GetGridViewColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        data: { gridName: gridName },
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ApprovalRequestList").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                var grid = $("#ApprovalRequestList").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}


function gridSaveColumn() {

    var grid = $("#ApprovalRequestList").data("kendoGrid");
    var columns = grid.columns;
    var gridName = "ApprovalRequestList";
    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: gridName, columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}

$("#columname").selectpicker({
    liveSearch: true
});

function ApproveOrReject(Id, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/ApprovalRequest/ChangeApprovedStatus',
                data: { Id: Id, approvedStatus: status },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        $('#ApprovalRequestList').data('kendoGrid').dataSource.read();
                        toastr.success(res.Message, "Success");
                        $("#txtReason").val("");
                        $("#modal-common").modal('hide');
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            $("#modal-common").modal('hide');
            return false;
        }
    }
    else if (status == "1") {
        if (!confirm('Are you sure, you want to Unapprove this Job Ticket?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(Id);
            $("#statusCode").val(1);
            $("#lblReason").text("Unapprove Reason ")
            $("#modal-common .modal-title").text("Unapprove Reason");
            return;
        }
        status = 1;
        statusText = "Unapprove";
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(Id);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

    var result = confirm("Are you sure want to " + statusText + "?");
    if (result) {
        $.ajax({
            type: "POST",
            url: '/ApprovalRequest/ChangeApprovedStatus',
            data: { Id: Id, approvedStatus: status },
            dataType: "json",
            success: function (res) {
                if (res.Code == 200) {
                    $('#ApprovalRequestList').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Msg, "Error");
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data", "Error");*/
            }
        });
        return false;
    }
}

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#id").val();
    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/ApprovalRequest/ChangeApprovedStatus',
        data: { Id: Id, approvedStatus: status, reason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                $('#ApprovalRequestList').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common").modal('hide');
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });
    $("#modal-common").modal('hide');
});