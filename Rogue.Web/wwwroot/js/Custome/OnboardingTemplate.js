var i = 0;

$(document).ready(function () {


    $(document).on("click", "#btnSaveSection", function (e) {
        var section = $("#modalAddEditSection #txtSection").val();
        if (section == undefined || section == "" || section == null) {
            toastr.info("Please enter section!", "Validation");
            return;
        }
        if ($('#Id').val() != undefined && $('#Id').val() != '')
            i = $('.sectionList .section').length + 1;

        var id = $('#modalAddEditSection #hdnid').val();
        if (id == undefined || id == '') // Insert
        {
            html = "<div class='col-sm-12 col-md-12 col-lg-12 section' id='main" + i + "'>";
            html += "<div class='row'><div class='col-sm-12 col-md-12 col-lg-12'><b id='sec" + i + "'>" + section + "</b>";
            html += "<span class='genIcon' role='button' id='not' data-toggle='dropdown' aria-haspopup='true' aria-expanded='false'><i class='fa fa-ellipsis-h'></i></span><div class='dropdown-menu hddropdown' aria-labelledby='not'><a class='dropdown-item' style='cursor: pointer;' onclick='RenameSection(" + i + ");' ><i class='fas fa-pen'></i> Rename Section</a><a class='dropdown-item' style='cursor: pointer;' onclick='DeleteSection(" + i + ")'><i class='fas fa-solid fa-trash'></i> Delete Section</a></div>";
            html += "<div id = 'sectask-" + i + "' class='row gutter-20 mb-2 taskList'></div><div class='row row-item' style='font-weight:bold;cursor:pointer' onclick='AddTask(" + i + ")'><i class='fa fa-plus'></i><span>Add Task</span></div></div></div> ";
            html += "</div><br id='main" + i + "'>";
            $(".sectionList").append(html);
            i++;
        }
        else // Update
        {
            $(".sectionList #main" + id + " div b").html(section);
        }
        $("#modalAddEditSection #txtSection").val('');
        $("#modalAddEditSection").modal('hide');

        $(".checkAllJTList").on("click", function () {
            var ele = this;
            var state = $(ele).is(':checked');
            var grid = $('#OnboardingTemplateGrid').data('kendoGrid');
            if (state == true) {
                $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
            }
            else {
                $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
            }
        });
    });

    $(document).on("click", "#btnAddSection", function (e) {
        $("#modalAddEditSection #txtSection").val('');
    });

    $("#modalAddEditTask").on("hidden.bs.modal", function () {
        $("#modalAddEditTask #txtTask").val('');
    });

    $(document).on("click", "#btnSaveTask", function (e) {
        var id = $('#modalAddEditTask #hdnid').val();
        var task = $("#modalAddEditTask #txtTask").val();
        if (task == undefined || task == "" || task == null) {
            toastr.info("Please enter Task!", "Validation");
            return;
        }

        var mode = $('#modalAddEditTask #hdnTaskMode').val();
        if (mode != undefined && mode == 'Add') {
            var taskId = $('.sectionList #sectask-' + id + ' .task').length + 1;

            var html = "<div id='task-" + taskId + "' class='col-md-8'><span id='task-" + taskId + "' class='task'>" + task + "</span>";
            html += "<span class='genIcon' role='button' id='not' data-toggle='dropdown' aria-haspopup='true' aria-expanded='false'><i class='fa fa-ellipsis-h'></i></span>";
            html += "<div class='dropdown-menu hddropdown' aria-labelledby='not'>";
            html += "<a class='dropdown-item' style='cursor: pointer;' onclick='RenameTask(" + id + "," + taskId + ");'><i class='fas fa-pen'></i> Rename Task</a><a class='dropdown-item' style='cursor: pointer;' onclick='DeleteTask(" + id + "," + taskId + ");'><i class='fas fa-solid fa-trash'></i> Delete Task</a>";
            html += "</div></div>";
            html += "<div class='col-md-2 taskdropdown-" + taskId + "'><select class='form-control assignedTo'><option value = ''> -- Select --</option></select></div>";
            $('div #' + 'sectask-' + id).append(html);
            FillEmployee(id, taskId);
        }
        else {  //Edit Mode
            var tid = $('#modalAddEditTask #hdnTaskId').val();
            $('div #sectask-' + id + ' #task-' + tid + ' span:first').html(task);
        }
        $("#modalAddEditTask #txtTask").val('');
        $("#modalAddEditTask").modal('hide');
    });

    $(document).on("submit", "#formOnboardingTemplate", function (e) {
        OnboardingTemplateValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {

                if (!form.valid()) {
                    return false;
                }
                else {
                    var i = 0;
                    var templateId = $('#Id').val();
                    $(".sectionList .section").each(function () {
                        var sectionName = $(this).find('div b').html();
                        arr.push({ name: "OnboardingTemplateSectionViewModel[" + i + "].SectionName", value: sectionName, type: "nvarchar" });
                        arr.push({ name: "OnboardingTemplateSectionViewModel[" + i + "].TemplateId", value: templateId, type: "Guid" });
                        var j = 0;
                        //$(this).find(".taskList span").each(function () {
                        $(this).find(".taskList .task").each(function () {
                            var task = $(this).text();
                            var employeeId = $(this).parent().next().find('.assignedTo').val();;
                            arr.push({ name: "OnboardingTemplateSectionViewModel[" + i + "].OnboardingTemplateTaskViewModel[" + j + "].Task", value: task, type: "nvarchar" });
                            arr.push({ name: "OnboardingTemplateSectionViewModel[" + i + "].OnboardingTemplateTaskViewModel[" + j + "].TemplateId", value: templateId, type: "Guid" });
                            arr.push({ name: "OnboardingTemplateSectionViewModel[" + i + "].OnboardingTemplateTaskViewModel[" + j + "].SectionId", value: i });
                            arr.push({ name: "OnboardingTemplateSectionViewModel[" + i + "].OnboardingTemplateTaskViewModel[" + j + "].EmployeeId", value: employeeId, type: "Guid" });
                            j++;
                        });
                        i++;
                    });

                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "/OnboardingTemplate/Index";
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


    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(document).on("change", "#columname", function (e) {
        var grid = $("#OnboardingTemplateGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Template Name", ColumnName)) {
            grid.showColumn("TemplateName");
        }
        else {
            grid.hideColumn("TemplateName");
        }
        if (findValueInArray("No. of Task", ColumnName)) {
            grid.showColumn("TaskCount");
        }
        else {
            grid.hideColumn("TaskCount");
        }
        if (findValueInArray("Assigned To", ColumnName)) {
            grid.showColumn("AssignedCount");
        }
        else {
            grid.hideColumn("AssignedCount");
        }
    });
    gridLoadHideColumn();

});


function gridLoadHideColumn() {
    var _url = '/OnboardingTemplate/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {

            if (response.Code == 200 && response.Data != null) {
                var grid = $("#OnboardingTemplateGrid").data("kendoGrid");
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

    var grid = $("#OnboardingTemplateGrid").data("kendoGrid");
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
        var _url = '/OnboardingTemplate/SaveGridColumnDynamic';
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

function OnboardingTemplateValidation() {
    $("#formOnboardingTemplate").validate({
        rules: {
            TemplateName: { required: true, maxlength: 100 }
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

function AddTask(id) {
    var taskId = $('.sectionList  #sectask-' + id + ' .task').length + 1;
    $('#modalAddEditTask #hdnid').val(id);
    $('#modalAddEditTask #hdnTaskId').val(taskId);
    $('#modalAddEditTask #hdnTaskMode').val('Add');
    $('#modalAddEditTask').modal('show');
}

function RenameTask(sectionId, taskId) {
    var task = $('div #sectask-' + sectionId + ' #task-' + taskId + ' span:first').text();
    $('#modalAddEditTask #hdnid').val(sectionId);
    $('#modalAddEditTask #hdnTaskId').val(taskId);
    $("#modalAddEditTask #txtTask").val(task);
    $('#modalAddEditTask #hdnTaskMode').val('Edit');
    $("#modalAddEditTask").modal('show');
}
function DeleteTask(sectionId, taskId) {
    $('#sectask-' + sectionId + ' #task-' + taskId).remove();
    $('#sectask-' + sectionId + ' .taskdropdown-' + taskId).remove();
}


function RenameSection(id) {
    var section = $(".sectionList #main" + id + " div b").html();
    $('#modalAddEditSection #hdnid').val(id)
    $("#modalAddEditSection #txtSection").val(section);
    $("#modalAddEditSection").modal('show');
}

function DeleteSection(id) {
    $(".sectionList #main" + id).remove();
}


function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchOnboardingTemplate() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#OnboardingTemplateGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchOnboardingTemplate();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("OnboardingTemplateGrid");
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


function deleteOnboardingTemplate(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/OnboardingTemplate/Delete?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#OnboardingTemplateGrid').data('kendoGrid').dataSource.read();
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



function OnboardingTemplateNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/OnboardingTemplate/OnboardingTemplateNameFilter"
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
                read: "/OnboardingTemplate/ApproveByFilter"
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
                url: '/OnboardingTemplate/ChangeApprovedStatus',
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
        if (!confirm('Are you sure, you want to Unapprove this Onboarding Profile?')) {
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
    var grid = $("#OnboardingTemplateGrid").data("kendoGrid");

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
                    url: '/OnboardingTemplate/ChangeApprovedStatus',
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
        toastr.info("Please select at least one Onboarding Profile.", "Validation");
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
        url: '/OnboardingTemplate/ChangeApprovedStatus',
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
    $('#OnboardingTemplateGrid').data('kendoGrid').dataSource.read();
}