function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    //if ($("#IsViewOnly").val() == 'True') {
    //    var f = document.forms['formItemCategory'];
    //    for (var i = 0, fLen = f.length; i < fLen; i++) {
    //        f.elements[i].disabled = true;
    //    }
    //    $('button').prop('disabled', false);
    //}
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $("#CategoryTreeList").data("kendoTreeList");
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $("#GLCodeId").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });
});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchItemCategory() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ItemCategoryGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchItemCategory();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ItemCategoryGrid");
}

function deleteItemCategoryRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ItemCategory/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#ItemCategoryGrid').data('kendoGrid').dataSource.read();
                } else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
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

function toggleParentCategory() {
    if ($('#IsSubCategory').is(':checked')) {
        $('#parentCategoryContainer').show();
        $("#parentCategoryContainer select").addClass('IsParentRequired');
    } else {
        $('#parentCategoryContainer').hide();
        $("#parentCategoryContainer select").removeClass('IsParentRequired');
        $("#ParentCategoryId").val('')
    }
}


$(document).ready(function () {

    toggleParentCategory();
    $('#IsSubCategory').change(function () {
        toggleParentCategory();
    });

    if ($("#ParentCategoryId").length > 0) {
        $("#ParentCategoryId").select2({
            templateResult: function (option) {
                if (!option.id) {
                    return option.text;
                }
                // Get the parent label from the data attribute
                var parentLabel = $(option.element).data('parent-label');
                var $option = $(
                    '<div style="display: flex; justify-content: space-between;">' +
                    '<span>' + option.text + '</span>' +
                    '<span style="color: #666;">' + parentLabel + '</span>' +
                    '</div>'
                );
                return $option;
            },
            templateSelection: function (option) {
                return option.text;
            }
        });
    }

    $(document).on("submit", "#formItemCategory", function (e) {
        ItemCategoryValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "Index";
                    toastr.success(res.Message, "Success");
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
$(document).on("change", "#columname", function (e) {
    var grid = $("#CategoryTreeList").data("kendoTreeList");
    var ColumnName = $("#columname").val();

    if (findValueInArray("Item Category Name", ColumnName)) {
        grid.showColumn("ItemCategoryName");
    } else {
        grid.hideColumn("ItemCategoryName");
    }

    if (findValueInArray("Description", ColumnName)) {
        grid.showColumn("CategoryDescription");
    } else {
        grid.hideColumn("CategoryDescription");
    }

    if (findValueInArray("Status", ColumnName)) {
        grid.showColumn("ApprovedStatus");
    } else {
        grid.hideColumn("ApprovedStatus");
    }

    if (findValueInArray("Approved By", ColumnName)) {
        grid.showColumn("ApprovedBy");
    } else {
        grid.hideColumn("ApprovedBy");
    }
});

    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/ItemCategory/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            var grid = $("#CategoryTreeList").data("kendoTreeList");
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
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


function gridSaveColumn() {

    var grid = $("#CategoryTreeList").data("kendoTreeList");
    var columns = grid.columns;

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
        var _url = '/ItemCategory/SaveGridColumnDynamic';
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

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ItemCategoryValidation() {
    $("#formItemCategory").validate({
        rules: {
            ItemCategoryName: { required: true, maxlength: 100 },
            GLCodeId: { required: true }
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

function ItemCatFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCategory/ItemCatFilter"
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
                read: "/ItemCategory/StatusFilter"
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
                read: "/ItemCategory/ApproveByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


// SuperAdmin only Grid approve /reject
function ApproveOrReject(id, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/ItemCategory/ChangeApprovedStatus',
                data: { ids: id, approvedStatus: status },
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
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else if (status == "1") {
        if (!confirm('Are you sure, you want to Unapprove this Item Category?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(EquipmentGLCodeId);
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
            $("#id").val(id);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#CategoryTreeList").data("kendoTreeList");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus");
        if (approvedStatus == "1") {
            var dataItem = grid.dataItem(row);
            idSArr.push(dataItem.id);
        }
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ItemCategory/ChangeApprovedStatus',
                    data: { ids: idSArr, approvedStatus: status },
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
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Item Category when the status is pending.", "Validation");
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
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/ItemCategory/ChangeApprovedStatus',
        data: { ids: IdS, approvedStatus: status, reason: txtReason },
        dataType: "json",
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

        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});
function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#ItemCategoryGrid').data('kendoGrid').dataSource.read();
}
$('#btnImportCustomer').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/ItemCategory/ItemCategoryUploadExcel";
    formData = new FormData();
    formData.append("files", $('#FileUpload')[0].files[0]);
    $.ajax({
        url: url,
        type: "POST",
        data: formData,
        cache: false,
        contentType: false, // Not to set any content header  
        processData: false, // Not to process data                                 
        success: function (res) {
            if (res.Code == 200) {

                if (res.Data && res.Data.length > 0) {
                    let html = '';
                    html += '<table style="display: block;height: 500px;overflow: scroll;" id="tblInvalidImportInputs" class="table" cellpadding="0" cellspacing="0">' +
                        '<thead><tr>' +
                        '<th style="width:150px">Category Name</th>' +
                        '<th style="width:150px">Make this as Sub Category</th>' +
                        '<th style="width:150px">Parent Category</th>' +
                        '<th style="width:150px">Description</th>' +
                        '<th style="width:150px">Reject Reason</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<tr><td>' + res.Data[i].CategoryName + '</td>';
                        html += '<td>' + res.Data[i].IsSubCategory + '</td>';
                        html += '<td>' + res.Data[i].ParentCategoryName + '</td>';
                        html += '<td>' + res.Data[i].Description + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#tblItemCategory .modal-body").html(html);
                    $("#tblItemCategory").modal('show');
                }

                $("#ItemCategoryGrid").data("kendoGrid").dataSource.read();
                $('#FileUpload').val('');
                toastr.success(res.Message, "Success");
                //window.location.reload();
            } else if (res.Code == 400) {
                toastr.info(res.Message, "Validation");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
        }
    });

});

function exportAllPages() {
    var request = GetGridDataSourceRequest("ItemCategoryGrid");
    var dataSource = $("#ItemCategoryGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ItemCategory/ExportAllItemCategory' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
function GetGridDataSourceRequest(gridName) {
    var grid = $("#" + gridName).data("kendoGrid");
    var parameterMap = grid.dataSource.transport.parameterMap;
    var sortData = grid.dataSource.sort();
    var filterData = grid.dataSource.filter();
    if (filterData != null && filterData != '') {
        $.each(filterData.filters, function (i, item) {
            item.value = isNaN(item.value) == true ? item.value.replace('&', '%26') : item.value;
            item.field = isNaN(item.field) == true ? item.field.replace('&', '%26') : item.field;
            item.value = isNaN(item.value) == true ? item.value.replace('#', '%23') : item.value;
        });
    }
    var groupData = grid.dataSource.group();
    var pageSizeData = grid.dataSource.pageSize();
    var pageData = grid.dataSource.page();
    var data = parameterMap({ sort: sortData, filter: filterData, group: groupData, page: pageData, pageSize: pageSizeData });
    var request = decodeURIComponent($.param(data));
    return request;
}

function AllDelete() {
    var idSArr = [];
    var grid = $("#CategoryTreeList").data("kendoTreeList");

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
                url: '/ItemCategory/AllDelete',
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
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }

    }
    else {
        toastr.info("Please select at least one Item Category.", "Validation");
    }
}

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    //if ($("#IsViewOnly").val() == 'True') {
    //    var f = document.forms['formItemCategory'];
    //    for (var i = 0, fLen = f.length; i < fLen; i++) {
    //        f.elements[i].disabled = true;
    //    }
    //    $('button').prop('disabled', false);
    //}
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $("#CategoryTreeList").data("kendoTreeList");
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $("#GLCodeId").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });
});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchItemCategory() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ItemCategoryGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchItemCategory();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ItemCategoryGrid");
}

function deleteItemCategoryRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ItemCategory/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#CategoryTreeList').data('kendoTreeList').dataSource.read();
                } else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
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

function toggleParentCategory() {
    if ($('#IsSubCategory').is(':checked')) {
        $('#parentCategoryContainer').show();
        $("#parentCategoryContainer select").addClass('IsParentRequired');
    } else {
        $('#parentCategoryContainer').hide();
        $("#parentCategoryContainer select").removeClass('IsParentRequired');
        $("#ParentCategoryId").val('')
    }
}


$(document).ready(function () {

    toggleParentCategory();
    $('#IsSubCategory').change(function () {
        toggleParentCategory();
    });

    if ($("#ParentCategoryId").length > 0) {
        $("#ParentCategoryId").select2({
            templateResult: function (option) {
                if (!option.id) {
                    return option.text;
                }
                // Get the parent label from the data attribute
                var parentLabel = $(option.element).data('parent-label');
                var $option = $(
                    '<div style="display: flex; justify-content: space-between;">' +
                    '<span>' + option.text + '</span>' +
                    '<span style="color: #666;">' + parentLabel + '</span>' +
                    '</div>'
                );
                return $option;
            },
            templateSelection: function (option) {
                return option.text;
            }
        });
    }

    $(document).on("submit", "#formItemCategory", function (e) {
        ItemCategoryValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "Index";
                    toastr.success(res.Message, "Success");
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(document).on("change", "#columname", function (e) {
        var grid = $("#CategoryTreeList").data("kendoTreeList");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Item Category Name", ColumnName)) {
            grid.showColumn("ItemCategoryName");
        }
        else {
            grid.hideColumn("ItemCategoryName");
        }
        if (findValueInArray("Description", ColumnName)) {
            grid.showColumn("CategoryDescription");
        }
        else {
            grid.hideColumn("CategoryDescription");
        }
    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/ItemCategory/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            var grid = $("#CategoryTreeList").data("kendoTreeList");
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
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


function gridSaveColumn() {

    var grid = $("#CategoryTreeList").data("kendoTreeList");
    var columns = grid.columns;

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
        var _url = '/ItemCategory/SaveGridColumnDynamic';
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

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ItemCategoryValidation() {
    $("#formItemCategory").validate({
        rules: {
            ItemCategoryName: { required: true, maxlength: 100 },
            GLCodeId: { required: true }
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

function ItemCatFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCategory/ItemCatFilter"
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
                read: "/ItemCategory/StatusFilter"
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
                read: "/ItemCategory/ApproveByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


// SuperAdmin only Grid approve /reject
function ApproveOrReject(id, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/ItemCategory/ChangeApprovedStatus',
                data: { ids: id, approvedStatus: status },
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
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else if (status == "1") {
        if (!confirm('Are you sure, you want to Unapprove this Item Category?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(EquipmentGLCodeId);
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
            $("#id").val(id);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#CategoryTreeList").data("kendoTreeList");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus");
        if (approvedStatus == "1") {
            var dataItem = grid.dataItem(row);
            idSArr.push(dataItem.id);
        }
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ItemCategory/ChangeApprovedStatus',
                    data: { ids: idSArr, approvedStatus: status },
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
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Item Category when the status is pending.", "Validation");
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
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/ItemCategory/ChangeApprovedStatus',
        data: { ids: IdS, approvedStatus: status, reason: txtReason },
        dataType: "json",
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

        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});
function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#ItemCategoryGrid').data('kendoGrid').dataSource.read();
}
$('#btnImportCustomer').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/ItemCategory/ItemCategoryUploadExcel";
    formData = new FormData();
    formData.append("files", $('#FileUpload')[0].files[0]);
    $.ajax({
        url: url,
        type: "POST",
        data: formData,
        cache: false,
        contentType: false, // Not to set any content header  
        processData: false, // Not to process data                                 
        success: function (res) {
            if (res.Code == 200) {

                if (res.Data && res.Data.length > 0) {
                    let html = '';
                    html += '<table style="display: block;height: 500px;overflow: scroll;" id="tblInvalidImportInputs" class="table" cellpadding="0" cellspacing="0">' +
                        '<thead><tr>' +
                        '<th style="width:150px">Category Name</th>' +
                        '<th style="width:150px">Make this as Sub Category</th>' +
                        '<th style="width:150px">Parent Category</th>' +
                        '<th style="width:150px">Description</th>' +
                        '<th style="width:150px">Reject Reason</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<tr><td>' + res.Data[i].CategoryName + '</td>';
                        html += '<td>' + res.Data[i].IsSubCategory + '</td>';
                        html += '<td>' + res.Data[i].ParentCategoryName + '</td>';
                        html += '<td>' + res.Data[i].Description + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#tblItemCategory .modal-body").html(html);
                    $("#tblItemCategory").modal('show');
                }

                $("#ItemCategoryGrid").data("kendoGrid").dataSource.read();
                $('#FileUpload').val('');
                toastr.success(res.Message, "Success");
                //window.location.reload();
            } else if (res.Code == 400) {
                toastr.info(res.Message, "Validation");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
        }
    });

});

function exportAllPages() {
    var request = GetGridDataSourceRequest("ItemCategoryGrid");
    var dataSource = $("#ItemCategoryGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ItemCategory/ExportAllItemCategory' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
function GetGridDataSourceRequest(gridName) {
    var grid = $("#" + gridName).data("kendoGrid");
    var parameterMap = grid.dataSource.transport.parameterMap;
    var sortData = grid.dataSource.sort();
    var filterData = grid.dataSource.filter();
    if (filterData != null && filterData != '') {
        $.each(filterData.filters, function (i, item) {
            item.value = isNaN(item.value) == true ? item.value.replace('&', '%26') : item.value;
            item.field = isNaN(item.field) == true ? item.field.replace('&', '%26') : item.field;
            item.value = isNaN(item.value) == true ? item.value.replace('#', '%23') : item.value;
        });
    }
    var groupData = grid.dataSource.group();
    var pageSizeData = grid.dataSource.pageSize();
    var pageData = grid.dataSource.page();
    var data = parameterMap({ sort: sortData, filter: filterData, group: groupData, page: pageData, pageSize: pageSizeData });
    var request = decodeURIComponent($.param(data));
    return request;
}

function AllDelete() {
    var idSArr = [];
    var grid = $("#CategoryTreeList").data("kendoTreeList");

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
                url: '/ItemCategory/AllDelete',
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
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }

    }
    else {
        toastr.info("Please select at least one Item Category.", "Validation");
    }
}

function initializeTreeList() {
    $("#CategoryTreeList").kendoTreeList({
        dataSource: {
            transport: {
                read: {
                    url: "/ItemCategory/GetCategoryHierarchy",
                    dataType: "json"
                }
            },
            schema: {
                data: "data", // very important if using ApiResponseModel
                model: {
                    id: "ItemCategoryId",
                    parentId: "ParentCategoryId",
                    fields: {
                        ItemCategoryId: { type: "number" },
                        ParentCategoryId: { type: "number", nullable: true },
                        ItemCategoryName: { type: "string" },
                        CategoryDescription: { type: "string" },
                        ApprovedStatus: { type: "number" },
                        ApprovedBy: { type: "string" },
                        RejectReason: { type: "string" }
                    },
                    expanded: true
                }
            }
        },
        columns: [
            {
                field: "ItemCategoryName",
                title: "Item Category Name",
                expandable: true,
                width: 300
            },
            {
                field: "CategoryDescription",
                title: "Description"
            },
            {
                field: "ApprovedStatus",
                title: "Status",
                template: function (d) {
                    if (d.ApprovedStatus == 1) return "<span class='badge badge-warning'>Pending</span>";
                    if (d.ApprovedStatus == 2) return "<span class='badge badge-success'>Approved</span>";
                    if (d.ApprovedStatus == 3) return "<span class='badge badge-danger'>Rejected</span>";
                    return "";
                },
                width: 150
            },
            {
                title: "Action",
                width: 200,
                template: function (dataItem) {
                    return "<a href='/ItemCategory/Edit?categoryId=" + dataItem.ItemCategoryId + "' class='grid-icon'><i class='far fa-edit'></i></a>";
                }
            }
        ]
    });
}

$(document).ready(function () {
    $.ajax({
        url: '/ItemCategory/GetCategoryHierarchy',
        type: 'GET',
        success: function (response) {
            let flatList = [];

            if (Array.isArray(response)) {
                flatList = response;
            } else if (response?.data && Array.isArray(response.data)) {
                flatList = response.data;
            } else {
                console.error("Unexpected API response structure", response);
                return;
            }

            $("#CategoryTreeList").kendoTreeList({
                dataSource: {
                    data: flatList,
                    schema: {
                        model: {
                            id: "ItemCategoryId",
                            parentId: "ParentCategoryId",
                            fields: {
                                ItemCategoryId: { type: "number" },
                                ParentCategoryId: { type: "number", nullable: true },
                                ItemCategoryName: { type: "string" },
                                CategoryDescription: { type: "string" },
                                ApprovedStatus: { type: "number" }
                            },
                        //    expanded: true
                        }
                    }
                },
                height: 540,
                columns: [
                    { field: "ItemCategoryName", title: "Item Category Name", expandable: true, width: 300 },
                    { field: "CategoryDescription", title: "Description" },
                    {
                        field: "ApprovedStatus", title: "Status", width: 150,
                        template: function (dataItem) {
                            if (dataItem.ApprovedStatus === 1) return "<span class='badge badge-warning'>Pending</span>";
                            if (dataItem.ApprovedStatus === 2) return "<span class='badge badge-success'>Approved</span>";
                            if (dataItem.ApprovedStatus === 3) return "<span class='badge badge-danger'>Rejected</span>";
                            return "";
                        }
                    },
                    {
                        title: "Action", width: 120,
                        template: function (dataItem) {
                            return `<a class='grid-icon' href='/ItemCategory/Edit?categoryId=${dataItem.ItemCategoryId}' title='Edit'><i class='far fa-edit'></i></a>
                                <a class='grid-icon' href='/ItemCategory/DetailView?categoryId=${dataItem.ItemCategoryId}' title='View'><i class='far fa-eye'></i></a>
                                <a class='grid-icon text-danger' href='javascript:void(0);' title='Delete' onclick='deleteItemCategoryRecord(${dataItem.ItemCategoryId})'><i class='fas fa-trash-alt'></i></a>`;
                        }
                    }
                ]
            });
        },
        error: function () {
            alert("Failed to load category hierarchy.");
        }
    });
});

// Tree builder from flat list
function buildTree(data, parentId) {
    if (!data) return [];
    return data.filter(item => item.ParentCategoryId === parentId)
        .map(item => ({
            ...item,
            items: buildTree(data, item.ItemCategoryId)
        }));
}
