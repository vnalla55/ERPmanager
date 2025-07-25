function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}


$(document).ready(function () {
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#JobClassTypesGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
});



function TaxableFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/JobClassTypes/TaxableFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchJobClassTypes() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#JobClassTypesGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchJobClassTypes();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("JobClassTypesGrid");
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

$(document).ready(function () {

    $("#BranchsIds").change(function () {
        var selectedBranches = $(this).val(); // Get selected branch IDs
        var idSArr = selectedBranches ? selectedBranches.map(Number) : [];
        if (selectedBranches.length > 0) {
            $.ajax({
                url: '/JobClassTypes/FillBillingTypeBasedOnBranch', // Change to your controller
                type: "POST",
                data: { branchIds: idSArr },
                dataType: "json",
                success: function (response) {
                    
                    if (response.Data != null) {
                        $("#BillingTypeIds").empty();
                        if (response.Data.length > 0) {
                            for (var i = 0; i < response.Data.length; i++) {
                                $("#BillingTypeIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                            }
                        }
                        $("#BillingTypeIds").trigger("chosen:updated");
                    }
                },
                error: function () {
                    alert("Error fetching billing types.");
                }
            });
        } else {
            $("#BillingTypeIds").empty(); // Clear if no branch selected
        }
    });

    $(document).on("change", ".category-checkbox", function (e) {
        /*$(".category-checkbox").on("change", function () {*/
        var isChecked = $(this).prop("checked");
        var parentId = $(this).val();

        // Select/Deselect all child checkboxes
        $("input[data-parent='" + parentId + "']").prop("checked", isChecked);

        // Check/uncheck parents if all children are selected
        updateParentSelection($(this));
    });

    // When a child checkbox is clicked
    $(document).on("change", ".category-checkbox", function (e) {
        /*$(".category-checkbox").on("change", function () {*/
        updateParentSelection($(this));
    });

    function updateParentSelection(childCheckbox) {
        var parentId = childCheckbox.attr("data-parent");

        if (parentId) {
            var parentCheckbox = $("input[value='" + parentId + "']");
            var allSiblings = $("input[data-parent='" + parentId + "']");
            var allChecked = allSiblings.length === allSiblings.filter(":checked").length;

            // Check parent if all children are checked, else uncheck
            parentCheckbox.prop("checked", allChecked);

            // Recursively update ancestors
            updateParentSelection(parentCheckbox);
        }
    }

    $(document).on("submit", "#formJobClassTypes", function (e) {
        JobClassTypesValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    var i = 0;
                    $('input[type="checkbox"]:checked').each(function () {
                        arr.push({ name: `ItemCategoryIds[${i}]`, value: $(this).val() });
                        i++;
                    });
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
    $("#GLCodeIdIncomeIds").select2({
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

    $(document).on("change", "#columname", function (e) {
        var grid = $("#JobClassTypesGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Job Type Name", ColumnName)) {
            grid.showColumn("JobClassTypeName");
        }
        else {
            grid.hideColumn("JobClassTypeName");
        }
        if (findValueInArray("GL Code Income", ColumnName)) {
            grid.showColumn("ListOfGLCodeIncome");
        }
        else {
            grid.hideColumn("ListOfGLCodeIncome");
        }
        if (findValueInArray("Branches Name", ColumnName)) {
            grid.showColumn("BranchesName");
        }
        else {
            grid.hideColumn("BranchesName");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BilligTypeName");
        }
        else {
            grid.hideColumn("BilligTypeName");
        }
        if (findValueInArray("Item Category", ColumnName)) {
            grid.showColumn("ItemCategoryName");
        }
        else {
            grid.hideColumn("ItemCategoryName");
        }
        if (findValueInArray("Tax Applicable", ColumnName)) {
            grid.showColumn("TaxApplicable");
        }
        else {
            grid.hideColumn("TaxApplicable");
        }
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }

    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/JobClassTypes/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                    var grid = $("#JobClassTypesGrid").data("kendoGrid");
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

    var grid = $("#JobClassTypesGrid").data("kendoGrid");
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
        var _url = '/JobClassTypes/SaveGridColumnDynamic';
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

function JobClassTypesValidation() {
    $("#formJobClassTypes").validate({
        rules: {
            JobClassTypeName: { required: true, maxlength: 100 },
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

function deleteJobClassType(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/JobClassTypes/DeleteJobClassTypes?jobClassId=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#JobClassTypesGrid').data('kendoGrid').dataSource.read();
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


function JobClassTypeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobClassTypes/JobClassTypeNameFilter"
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
                read: "/Common/StatusFilter"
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
                read: "/JobClassTypes/ApproveByFilter"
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
                url: '/JobClassTypes/ChangeApprovedStatus',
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
        if (!confirm('Are you sure, you want to Unapprove this Job Types?')) {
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
    var grid = $("#JobClassTypesGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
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
                    url: '/JobClassTypes/ChangeApprovedStatus',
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
        toastr.info("Please select at least one Job Types  when the status is pending.", "Validation");
    }
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#JobClassTypesGrid").data("kendoGrid");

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
                url: '/JobClassTypes/AllDelete',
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
        toastr.info("Please select at least one Job Types.", "Validation");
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
        url: '/JobClassTypes/ChangeApprovedStatus',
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
    $('#JobClassTypesGrid').data('kendoGrid').dataSource.read();
}
function ShowLeaseLocation(data) {
    var branchesName = "";
    if (data != null && data != undefined) {
        if (data.BranchesName != null && data.BranchesName.length > 1)
            if (data.BranchesName.length > 40)
                branchesName = data.BranchesName.replace(/@,@ /g, ",").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + data.BranchesName + '`,`' + data.JobClassTypeName + '`,`0`)">...more</a>';
            else
                branchesName = data.BranchesName.replace(/@,@ /g, ",");
    }
    return branchesName;
}

function ShowBilligType(data) {
    var branchesName = "";
    if (data != null && data != undefined) {
        if (data.BilligTypeName != null && data.BilligTypeName.length > 1)
            if (data.BilligTypeName.length > 40)
                branchesName = data.BilligTypeName.replace(/@,@ /g, ",").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + data.BilligTypeName + '`,`' + data.JobClassTypeName + '`,`1`)">...more</a>';
            else
                branchesName = data.BilligTypeName.replace(/@,@ /g, ",");
    }
    return branchesName;
}

function ShowItemCategory(data) {
    var branchesName = "";
    if (data != null && data != undefined) {
        if (data.ItemCategoryName != null && data.ItemCategoryName.length > 1)
            if (data.ItemCategoryName.length > 40)
                branchesName = data.ItemCategoryName.replace(/@,@ /g, ",").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + data.ItemCategoryName + '`,`' + data.JobClassTypeName + '`,`2`)">...more</a>';
            else
                branchesName = data.ItemCategoryName.replace(/@,@ /g, ",");
    }
    return branchesName;
}
function ViewLeaseLocation(BranchName, JobClassTypeName,type=0) {
    $("#ViewNote").modal('show');
    $("#ViewNote .modal-title .modal-title").text(JobClassTypeName + " - Branches");
    const tableBody = $('#BranchTable');
    tableBody.empty();
    if (type == "0") {
        $("#ViewNote .modal-title .modal-title").text(JobClassTypeName + " - Branches");
        tableBody.append('<thead class="table-dark"><tr><th>#</th><th>Branch Location</th></tr></thead>')
    }
    else if (type == "1") {
        $("#ViewNote .modal-title .modal-title").text(JobClassTypeName + " - Billig Types");
        tableBody.append('<thead class="table-dark"><tr><th>#</th><th>Billig Type</th></tr></thead>')
    }
    else if (type == "2") {
        $("#ViewNote .modal-title .modal-title").text(JobClassTypeName + " - Item Categories");
        tableBody.append('<thead class="table-dark"><tr><th>#</th><th>Item Category</th></tr></thead>')
    }
    BranchName.split("@,@").forEach((name, index) => {
        const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
        tableBody.append(row); // Append the row to the table body
    });
    tableBody.append('</tbody>')
    $("#ViewNote").modal('show');
}

function ExportJobCTypeAllPages() {
    var request = GetGridDataSourceRequest("JobClassTypesGrid");
    var dataSource = $("#JobClassTypesGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/JobClassTypes/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}