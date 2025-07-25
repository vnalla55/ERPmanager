function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {

    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formAFENumber'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $('button').prop('disabled', false);
    }

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });


    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#AFENumberGrid").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });
        var _url = '/AFENumber/Delete';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected AFENumbers?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (d) {
                        if (d.status) {
                            $('#AFENumberGrid').data('kendoGrid').dataSource.read();
                            toastr.success(res.Message, "Success");
                        }
                        else {
                            toastr.success(res.Message, "Error");
                        }
                    },
                    error: function (err) {
                        toastr.error(err, "Error");
                    }
                });
            }
        }
        else {
            toastr.info('Please select at least one AFE Number.', "Validation");
        }
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#JobTicketCategoryGrid").data("kendoGrid");
        var selectedColumns = $("#columname").val();

        if (findValueInArray("Category Name", selectedColumns)) {
            grid.showColumn("Name");
        } else {
            grid.hideColumn("Name");
        }

        if (findValueInArray("Created On", selectedColumns)) {
            grid.showColumn("CreatedDate");
        } else {
            grid.hideColumn("CreatedDate");
        }

        if (findValueInArray("Created By", selectedColumns)) {
            grid.showColumn("CreatedByName");
        } else {
            grid.hideColumn("CreatedByName");
        }

         grid.dataSource.read();
    });
    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#AFENumberGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
});

//Super Admin All Checked JT Approve / Reject 

function gridLoadHideColumn() {
    var _url = '/JobTicketCategory/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#JobTicketCategoryGrid").data("kendoGrid");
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
                newOrder.unshift({ ColumnName: 'Select' });
                var grid = $("#JobTicketCategoryGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === "Select" || this.title === "Select") {
                                grid.reorderColumn(0, this); // Move "select" to index 0
                            } else {
                                if (this.field === field.ColumnName) {
                                    grid.reorderColumn(i, this);
                                }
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

$(document).on("submit", "#formJobCategory", function (e) {
    e.preventDefault();
    var form = $(this);

    form.ajaxSubmit({
        beforeSubmit: function () {
            if (!form.valid()) return false;
        },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                window.location.href = '/JobTicketCategory/Index';
            } else {
                toastr.error(res.Message || "Error");
            }
        },
        error: function () {
            toastr.error("Server error.");
        }
    });
    return false;
});

function JobTicketCategoryValidation() {
    $("#formJobCategory").validate({
        rules: {
            Name: { required: true, maxlength: 100 }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function gridSaveColumn() {

    var grid = $("#JobTicketCategoryGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if (obj != undefined) {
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
        }
    });

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'AFENumberId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'AFENumberId') {
    //            arr.push(data);
    //        }
    //        //arr.push(data);
    //    }
    //}

    //var columnList = JSON.stringify(columnsLists);

    if (arr.length > 0) {
        var _url = '/JobTicketCategory/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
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

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}

//function deleteAFENumber(id) {
//    if (confirm('Are you sure, you want to delete ?')) {
//        var _url = "/AFENumber/Delete?Id=" + id;
//        $.ajax({
//            url: _url,
//            success: function (response) {
//                if (response.Code == 200) {
//                    toastr.success(response.Message, "Success");
//                    $('#AFENumberGrid').data('kendoGrid').dataSource.read();
//                } else {
//                    toastr.error(response.Message, "Error");
//                }
//            },
//            error: function (jqXHR) {
//                toastr.error("Internal server error", "Error");
//            },
//            complete: function (jqXHR, status) {
//            }
//        });
//    }
//}

function AFEFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/AFEFilter"
            }
        },
        optionLabel: "--Select--"
    });
}



function ByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/ByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ApproveByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/ApproveByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/AFENumber/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchAFENumber() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#AFENumberGrid").data("kendoGrid").dataSource.page(1);
    }
}


$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchAFENumber();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("AFENumberGrid");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        //$("#" + gridName).data("kendoGrid").dataSource.read();
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}


$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});
function AFENumberValidation() {
    $("#formAFENumber").validate({
        rules: {
            AFENumberOrAFEProperty: { required: true, maxlength: 100 },
            CustomerId: { required: true },
            LeaseLocationId: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function AFEApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }

    var statuscode = 2;
    var _url = '/AFENumber/AFEApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { afeIdS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");

            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
            } else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllJTList').prop('checked', false);
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function AFEReject(Id) {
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
    var statuscode = 3;
    var _url = '/AFENumber/AFEApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { afeIdS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#AFENumberGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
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
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }
    var _url = '/AFENumber/AFEApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { afeIdS: IdS, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
                ClearCommonModal();
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");
                ClearCommonModal();
            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
                ClearCommonModal();
            }
            else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllJTList').prop('checked', false);
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#JobTicketCategoryGrid').data('kendoGrid').dataSource.read();
}

function ViewMoreBranchList(branchNames, AFENumberOrAFEProperty) {
    $("#ViewMoreBranches").modal('show');
    $("#ViewMoreBranches .modal-title .modal-title").text(AFENumberOrAFEProperty + " - Branch Locations");

    let namesArray = branchNames.split("#").map(name => name.trim());
    let trhtml = "";
    namesArray.forEach((name, index) => {
        trhtml += `
                    <tr>
                      <td>${index + 1}</td> 
                      <td>${name}</td>      
                    </tr>`;
    });
    $("#ViewMoreBranches #tblViewMoreBranches tbody").html('');
    $("#ViewMoreBranches #tblViewMoreBranches tbody").append(trhtml);
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#AFENumberGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {
        if (!confirm('Are you sure, you want to Delete ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/AFENumber/AllDelete',
                data: { ids: idSArr },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        CommonGridRefresh();
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        CommonGridRefresh();
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    }
                    else {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    }
                    $('.checkAllJTList').prop('checked', false);

                },
                error: function () {
                }
            });
            return false;
        }
    }
    else {
        toastr.info("Please select at least one AFE.", "Validation");
    }
}

function onEditClick(e) {
    e.preventDefault();
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));

    if (dataItem && dataItem.Id) {
        window.location.href = '/JobTicketCategory/Edit?id=' + dataItem.Id;
    } else {
        toastr.error("Invalid item selected for edit.");
    }
}

function onDeleteClick(e) {
    e.preventDefault();
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));

    if (dataItem && dataItem.Id) {
        if (confirm("Are you sure you want to delete this category?")) {
            $.ajax({
                url: '/JobTicketCategory/Delete?id=' + dataItem.Id,
                type: 'POST',
                success: function (res) {
                    if (res.Code === 200) {
                        $('#JobTicketCategoryGrid').data('kendoGrid').dataSource.read();
                        toastr.success(res.Message || "Deleted successfully", "Success");
                    } else {
                        toastr.error(res.Message || "Deletion failed", "Error");
                    }
                },
                error: function () {
                    toastr.error("Server error while deleting.", "Error");
                }
            });
        }
    } else {
        toastr.error("Invalid item selected for delete.", "Error");
    }
}

