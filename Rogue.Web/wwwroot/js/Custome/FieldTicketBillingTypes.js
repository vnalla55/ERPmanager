function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}


//$(document).ready(function () {


//});
$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchBillingTypes() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#BillingTypesGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchBillingTypes();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("BillingTypesGrid");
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

// Convert flat list to hierarchical
//function convertToTree(items, parentId = null) {
//    return items
//        .filter(i => i.ParentId === parentId)
//        .map(i => ({
//            id: i.Id,
//            text: i.GLCode,
//            items: convertToTree(items, i.Id)
//        }));
//}
function convertToTree(items, parentId = null, parentLabel = null) {
    return items
        .filter(i => i.ParentId === parentId)
        .map(i => ({
            id: i.Id,
            text: i.GLCode?.trim() || "(Missing GL Code)",
            parentLabel: parentLabel ? `Sub of ${parentLabel}` : i.AccountType,
            items: convertToTree(items, i.Id, i.GLCode)
        }));
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#BillingTypesGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
    //$("#GLCodeIdIncomeIds").select2({
    //    templateResult: function (option) {
    //        if (!option.id) {
    //            return option.text;
    //        }
    //        // Get the parent label from the data attribute
    //        var parentLabel = $(option.element).data('parent-label');
    //        var $option = $(
    //            '<div style="display: flex; justify-content: space-between;">' +
    //            '<span>' + option.text + '</span>' +
    //            '<span style="color: #666;">' + parentLabel + '</span>' +
    //            '</div>'
    //        );
    //        return $option;
    //    },
    //    templateSelection: function (option) {
    //        return option.text;
    //    }
    //});

    // glCodeTreeData and preselectedGlCodeIds are defined globally from Razor
    var treeData = convertToTree(glCodeTreeData);
    console.log(treeData);
    $("#glCodeDropdownTree").kendoDropDownTree({
        dataSource: {
            data: treeData,
            schema: {
                model: {
                    id: "id",
                    hasChildren: "items", // this enables expand/collapse
                    children: "items",    // tells Kendo where the child nodes are
                    fields: {
                        id: { type: "string" },
                        text: { type: "string" },
                        parentLabel: { type: "string" }
                    }
                }
            }
        },
        dataTextField: "text",
        dataValueField: "id",
        placeholder: "Select GL Codes",
        filter: "contains",
        checkboxes: {
            checkChildren: true
        },
        loadOnDemand: false,
        autoClose: false,
        valuePrimitive: true,
        tagTemplate:
            "<span class='k-button k-button-md k-rounded-md k-button-solid k-button-solid-base'>" +
            "#: dataItem.text # <small style='color: #888;'>| #: dataItem.parentLabel #</small>" +
            "</span>",
        change: function (e) {
            const selected = this.value();
            $("#GLCodeIdIncomeIds").val(selected.join(','));
        }
    });

    // Pre-select if editing
    var tree = $("#glCodeDropdownTree").data("kendoDropDownTree");
    tree.value(preselectedGlCodeIds);
    $("#GLCodeIdIncomeIds").val(preselectedGlCodeIds.join(','));

    if ($("#IsSystemRecord").val() == 'True') {
        $('#BilingTypeName').css('pointer-events', 'none');
        $('#BilingTypeName').prop('readonly', true);
    }
    $(document).on("submit", "#formBillingTypes", function (e) {

        //if ($("#IsSystemRecord").val() == 'True') {
        //    toastr.info("You can't update this system record.", "Validation");
        //    return false;
        //}

        BillingTypesValidation();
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
                } else {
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
        var grid = $("#BillingTypesGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Biling Type Name", ColumnName)) {
            grid.showColumn("BilingTypeName");
        }
        else {
            grid.hideColumn("BilingTypeName");
        }
        if (findValueInArray("Code Name", ColumnName)) {
            grid.showColumn("CodeName");
        }
        else {
            grid.hideColumn("CodeName");
        }
        if (findValueInArray("Branches Name", ColumnName)) {
            grid.showColumn("BranchesName");
        }
        else {
            grid.hideColumn("BranchesName");
        }
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }

    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/BillingType/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#BillingTypesGrid").data("kendoGrid");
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
                var grid = $("#BillingTypesGrid").data("kendoGrid");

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

    var grid = $("#BillingTypesGrid").data("kendoGrid");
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
        var _url = '/BillingType/SaveGridColumnDynamic';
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

function BillingTypesValidation() {
    $("#formBillingTypes").validate({
        ignore: ".ignore",
        rules: {
            BilingTypeName: { required: true, maxlength: 100 },
            CodeName: { maxlength: 100 },
            BranchsIds: { required: true }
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

function deleteBillingType(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/BillingType/DeleteBillingType?BilingTypeId=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#BillingTypesGrid').data('kendoGrid').dataSource.read();
                }
                else {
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

function BillingTypeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BillingType/BillingTypeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function BillingTypeCodeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BillingType/BillingTypeCodeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ShowLeaseLocation(data) {
    var branchesName = "";
    if (data != null && data != undefined) {
        if (data.BranchesName != null && data.BranchesName.length > 1)
            if (data.BranchesName.length > 40)
                branchesName = data.BranchesName.replace(/@,@ /g, ",").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + data.BranchesName + '`,`' + data.BilingTypeName + '`)">...more</a>';
            else
                branchesName = data.BranchesName.replace(/@,@ /g, ",");
    }
    return branchesName;
}
function ViewLeaseLocation(BranchName, BilingTypeName) {
    $("#ViewNote").modal('show');
    $("#ViewNote .modal-title .modal-title").text(BilingTypeName + " - Branches");
    const tableBody = $('#BranchTable tbody');
    tableBody.empty();
    BranchName.split("@,@").forEach((name, index) => {
        const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
        tableBody.append(row); // Append the row to the table body
    });
    $("#ViewNote").modal('show');
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#BillingTypesGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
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
                url: '/BillingType/AllDelete',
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
        toastr.info("Please select at least one Billing Types", "Validation");
    }
}
function CommonGridRefresh() {
    $('#BillingTypesGrid').data('kendoGrid').dataSource.read();
}

function ExportBilTypeAllPages() {
    var request = GetGridDataSourceRequest("BillingTypesGrid");
    var dataSource = $("#BillingTypesGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/BillingType/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
