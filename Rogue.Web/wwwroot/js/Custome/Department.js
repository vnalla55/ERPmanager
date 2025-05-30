let suppressBranchLocationChange = true;
function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}
$('#DepartmentManagerId').on('change', function () {
    const selectedValue = $(this).val();
    const $dm = $('#DepartmentManagerId');
    const $alt = $('#AlternateApproverId');
    const altSelectedValue = $("#PreSelectedAlternateApproverId").val();
    if ($alt.hasClass("select2-hidden-accessible")) {
        $alt.select2('destroy');
    }
    let altHtml = '';
    $dm.find('optgroup').each(function () {
        const label = $(this).attr('label');
        let groupOptions = '';

        $(this).find('option').each(function () {
            const val = $(this).val();
            const text = $(this).text();
            if (val !== selectedValue && val !== "") {
                groupOptions += `<option value="${val}">${text}</option>`;
            }
        });

        if (groupOptions) {
            altHtml += `<optgroup label="${label}">${groupOptions}</optgroup>`;
        }
    });
    if (!altHtml) {
        $dm.find('option').each(function () {
            const val = $(this).val();
            const text = $(this).text();
            if (val !== selectedValue && val !== "") {
                altHtml += `<option value="${val}">${text}</option>`;
            }
        });
    }
    $alt.html(altHtml);
    $alt.select2({
        width: '100%',
        placeholder: 'Select an option',
        allowClear: true,
        templateResult: function (data) {
            const optgroup = $(data.element).parent('optgroup').attr('label');
            return optgroup ? $('<span>' + data.text + '</span>') : data.text;
        },
        templateSelection: function (data) {
            const optgroup = $(data.element).parent('optgroup').attr('label');
            return optgroup ? $('<span>' + data.text + '</span>') : data.text;
        }
    });
    $alt.val(altSelectedValue).trigger('change');
});



function FirstTimeDepartmentSelect() {
    const $dropdown = $('#BranchLocationIds');
    $dropdown.select2({
        placeholder: "Select Branch Location(s)",
        width: 'resolve'
    });

    // Load pre-selected Branch values
    const selectedValues = JSON.parse($dropdown.attr('data-selected-values') || '[]');
    if (selectedValues && selectedValues.length > 0) {
        $dropdown.val(selectedValues).trigger('change');
    }

    suppressBranchLocationChange = false;

    const $dm = $('#DepartmentManagerId');
    const selectedValue = $dm.val();
    const $alt = $('#AlternateApproverId');
    const altSelectedValue = $('#PreSelectedAlternateApproverId').val();

    if ($alt.hasClass("select2-hidden-accessible")) {
        $alt.select2('destroy');
    }
    $alt.empty();
    $dm.find('option').each(function () {
        const $option = $(this);
        if ($option.val() !== selectedValue && $option.val() !== "") {
            $alt.append($option.clone());
        }
    });
    $alt.select2({
        placeholder: "Select an option",
        width: 'resolve',
        templateResult: function (data) {
            var optgroup = $(data.element).parent('optgroup').attr('label');
            return optgroup ? $('<span>' + data.text + '</span>') : data.text;
        },
        templateSelection: function (data) {
            var optgroup = $(data.element).parent('optgroup').attr('label');
            return optgroup ? $('<span>' + data.text + '</span>') : data.text;
        }
    });
    if (altSelectedValue) {
        const upperVal = altSelectedValue.toUpperCase();
        if ($alt.find(`option[value="${upperVal}"]`).length > 0) {
            $alt.val(upperVal).trigger('change');
        }
    }

}


$(document).ready(function () {

    //$(function () {
    //    const $dropdown = $('#BranchLocationIds');
    //    $dropdown.select2({
    //        placeholder: "Select Branch Location(s)",
    //        width: 'resolve'
    //    });

    //    // Read hidden field and set values
    //    const selectedValues = JSON.parse($dropdown.attr('data-selected-values') || '[]');
    //    if (selectedValues != null) {
    //    if (selectedValues.length > 0) {
    //        $dropdown.val(selectedValues).trigger('change');
    //        }
    //    }
    //    suppressBranchLocationChange = false;
    //});
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#gridDepartment').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

    $('#DepartmentManagerId').select2({
        placeholder: "Select an option",
        width: 'resolve',
        templateResult: function (data) {
            var optgroup = $(data.element).parent('optgroup').attr('label');
            if (optgroup) {
                return $('<span>' + data.text + '</span>');
            }
            return data.text;
        },
        templateSelection: function (data) {
            var optgroup = $(data.element).parent('optgroup').attr('label');
            if (optgroup) {
                return $('<span>' + data.text + '</span>');
            }
            return data.text;
        }
    });


    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formDepartment'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $('button').prop('disabled', false);
    }

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    FirstTimeDepartmentSelect();
});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchDepartment() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#gridDepartment").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchDepartment();
    }
});

function deleteDepartment(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/Department/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#gridDepartment').data('kendoGrid').dataSource.read();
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

$(document).on("change", "#BranchLocationIds", function (e) {
    if (suppressBranchLocationChange) return;
    const selectedIds = $(this).val();
    if (!selectedIds || selectedIds.length === 0) return;
    debugger;
    $("#DepartmentManagerId").empty();
    const $selectDM = $('#DepartmentManagerId');
    const allDepartmentManagers = [];
    const seenManagerIds = new Set();
    const requests = selectedIds.map(branchId => {
        return $.ajax({
            url: '/Department/FillUserDdl?branchLocationId=' + branchId,
            type: "GET",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8"
        });
    });

    $.when.apply($, requests).done(function () {
        let responses = [];

        if (requests.length === 1) {
            // Single response: arguments = [data, statusText, jqXHR]
            responses = [[arguments[0], arguments[1], arguments[2]]];
        } else {
            // Multiple responses: arguments = [ [data1, status1, xhr1], [data2, status2, xhr2], ... ]
            responses = Array.from(arguments);
        }

        responses.forEach(function (res) {
            const response = res[0];
            if (response && response.Code === 200 && response.Data?.ListOfDepartmentManager) {
                allDepartmentManagers.push(...response.Data.ListOfDepartmentManager);
            }
        });

        const groupedData = allDepartmentManagers.reduce((groups, item) => {
            if (seenManagerIds.has(item.Value)) return groups;
            seenManagerIds.add(item.Value);

            const groupName = item.Group?.Name || "Unknown";
            if (!groups[groupName]) groups[groupName] = [];
            groups[groupName].push(item);
            return groups;
        }, {});

        for (const group in groupedData) {
            const $optgroup = $('<optgroup>').attr('label', group);
            groupedData[group].forEach(manager => {
                const $option = $('<option>')
                    .attr('value', manager.Value)
                    .text(manager.Text);
                $optgroup.append($option);
            });
            $selectDM.append($optgroup);
        }
        $selectDM.val(null).trigger('change');
    }).fail(function () {
        console.error("One or more FillUserDdl requests failed.");
    });
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("gridDepartment");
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
    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#gridCustomer").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });
        var _url = '/Department/Delete';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected Customer?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (d) {
                        if (d.status) {
                            $('#gridCustomer').data('kendoGrid').dataSource.read();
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
            toastr.info('Please select at least one Customer.', "Validation");
        }
    });

    $(document).on("submit", "#formDepartment", function (e) {
        DeptCustomerValidation();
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
        var grid = $("#gridDepartment").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Departments Name", ColumnName)) {
            grid.showColumn("DepartmentName");
        }
        else {
            grid.hideColumn("DepartmentName");
        }
        if (findValueInArray("No. of  Users", ColumnName)) {
            grid.showColumn("NoOfUsers");
        }
        else {
            grid.hideColumn("NoOfUsers");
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
    var _url = '/Department/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                    var grid = $("#gridDepartment").data("kendoGrid");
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

    var grid = $("#gridDepartment").data("kendoGrid");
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
        var _url = '/Department/SaveGridColumnDynamic';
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

function DeptCustomerValidation() {
    $("#formDepartment").validate({
        rules: {
            DepartmentName: { required: true, maxlength: 100 },
            BranchLocationIds: { required: true },
            Status: { required: true },
            DepartmentManagerId: { required: true },
            AlternateApproverId: { required: true },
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

function DepartmentNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Department/DepartmentNameFilter"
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
                read: "/Department/StatusFilter"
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
                read: "/Department/ApproveByFilter"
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
                url: '/Department/ChangeApprovedStatus',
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
        if (!confirm('Are you sure, you want to Unapprove this Department?')) {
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
    var grid = $("#gridDepartment").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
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
                    url: '/Department/ChangeApprovedStatus',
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
        toastr.info("Please select at least one Departments.", "Validation");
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
        url: '/Department/ChangeApprovedStatus',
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
    $('#gridDepartment').data('kendoGrid').dataSource.read();
}
