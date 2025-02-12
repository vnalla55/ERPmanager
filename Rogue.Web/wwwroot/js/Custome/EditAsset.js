var fdata = new FormData();
var fileCollection = new Array;



$(document).ready(function () {
    $("#SearchResrveText").keypress(function (event) {
        if (event.which == 13) {
            SearchResrve();
        }
    });

    $("#SearchIncomeText").keypress(function (event) {
        if (event.which == 13) {
            ReadParamAssetTicketDetails();
        }
    });


    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    //Details Tab - Columns hide show
    $(document).on("change", "#columDetails", function (e) {
        var grid = $("#ManageAssetDetailGrid").data("kendoGrid");
        var ColumnName = $("#columDetails").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("Date");
        }
        else {
            grid.hideColumn("Date");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("Status");
        }
        else {
            grid.hideColumn("Status");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Customer Rep.", ColumnName)) {
            grid.showColumn("CustomerRepName");
        }
        else {
            grid.hideColumn("CustomerRepName");
        }
        if (findValueInArray("Start Date", ColumnName)) {
            grid.showColumn("StartDate");
        }
        else {
            grid.hideColumn("StartDate");
        }
        if (findValueInArray("End Date", ColumnName)) {
            grid.showColumn("EndDate");
        }
        else {
            grid.hideColumn("EndDate");
        }
        if (findValueInArray("Branch Location", ColumnName)) {
            grid.showColumn("BranchLocationName");
        }
        else {
            grid.hideColumn("BranchLocationName");
        }
        if (findValueInArray("Asset Location", ColumnName)) {
            grid.showColumn("AssetLocationName");
        }
        else {
            grid.hideColumn("AssetLocationName");
        }
        if (findValueInArray("Assigned To", ColumnName)) {
            grid.showColumn("AssignedToName");
        }
        else {
            grid.hideColumn("AssignedToName");
        }
        if (findValueInArray("Notes", ColumnName)) {
            grid.showColumn("Notes");
        }
        else {
            grid.hideColumn("Notes");
        }
    });

    //Documents Tab - Columns hide show
    $(document).on("change", "#columnDocument", function (e) {
        var grid = $("#ManageDocumentGrid").data("kendoGrid");
        var ColumnName = $("#columnDocument").val();
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Description", ColumnName)) {
            grid.showColumn("Description");
        }
        else {
            grid.hideColumn("Description");
        }
        if (findValueInArray("File Type", ColumnName)) {
            grid.showColumn("FileExtension");
        }
        else {
            grid.hideColumn("FileExtension");
        }
        if (findValueInArray("File Name", ColumnName)) {
            grid.showColumn("DisplayName");
        }
        else {
            grid.hideColumn("DisplayName");
        }
        if (findValueInArray("Document Type", ColumnName)) {
            grid.showColumn("DocumentTypeName");
        }
        else {
            grid.hideColumn("DocumentTypeName");
        }
        if (findValueInArray("Start Date", ColumnName)) {
            grid.showColumn("StartDate");
        }
        else {
            grid.hideColumn("StartDate");
        }
        if (findValueInArray("Expiration Date", ColumnName)) {
            grid.showColumn("ExpirationDate");
        }
        else {
            grid.hideColumn("ExpirationDate");
        }
        if (findValueInArray("Added By", ColumnName)) {
            grid.showColumn("AddedByName");
        }
        else {
            grid.hideColumn("AddedByName");
        }
    });

    //Reserve Tab -  Columns hide show
    $(document).on("change", "#columnReservation", function (e) {
        var grid = $("#ManageResrveGrid").data("kendoGrid");
        var ColumnName = $("#columnReservation").val();
        if (findValueInArray("Date Reserved", ColumnName)) {
            grid.showColumn("DateReserved");
        }
        else {
            grid.hideColumn("DateReserved");
        }
        if (findValueInArray("Reserve Type", ColumnName)) {
            grid.showColumn("ReserveTypeName");
        }
        else {
            grid.hideColumn("ReserveTypeName");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Customer Rep.", ColumnName)) {
            grid.showColumn("CustomerRepresentativeName");
        }
        else {
            grid.hideColumn("CustomerRepresentativeName");
        }
        if (findValueInArray("Start Date", ColumnName)) {
            grid.showColumn("StartDate");
        }
        else {
            grid.hideColumn("StartDate");
        }
        if (findValueInArray("End Date", ColumnName)) {
            grid.showColumn("EndDate");
        }
        else {
            grid.hideColumn("EndDate");
        }
        if (findValueInArray("Branch Location", ColumnName)) {
            grid.showColumn("BranchLocationName");
        }
        else {
            grid.hideColumn("BranchLocationName");
        }
        if (findValueInArray("Asset Location", ColumnName)) {
            grid.showColumn("AssetLocationName");
        }
        else {
            grid.hideColumn("AssetLocationName");
        }
        if (findValueInArray("Assigned To", ColumnName)) {
            grid.showColumn("AssignedToName");
        }
        else {
            grid.hideColumn("AssignedToName");
        }
        if (findValueInArray("Notes", ColumnName)) {
            grid.showColumn("Notes");
        }
        else {
            grid.hideColumn("Notes");
        }
    });

    //Income Tab -  Columns hide show
    $(document).on("change", "#columnIncome", function (e) {
        var grid = $("#AssetTicketDetailsGrid").data("kendoGrid");
        var ColumnName = $("#columnIncome").val();
        if (findValueInArray("Service Date", ColumnName)) {
            grid.showColumn("ServiceDate");
        }
        else {
            grid.hideColumn("ServiceDate");
        }
        if (findValueInArray("Ticket #", ColumnName)) {
            grid.showColumn("JobTicketNo");
        }
        else {
            grid.hideColumn("JobTicketNo");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Ordered By", ColumnName)) {
            grid.showColumn("OrderedBy");
        }
        else {
            grid.hideColumn("OrderedBy");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Lease Location", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("AFE", ColumnName)) {
            grid.showColumn("AFENumber");
        }
        else {
            grid.hideColumn("AFENumber");
        }
        if (findValueInArray("Ticket Total ($)", ColumnName)) {
            grid.showColumn("TicketTotal");
        }
        else {
            grid.hideColumn("TicketTotal");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingTypeName");
        }
        else {
            grid.hideColumn("BillingTypeName");
        }
        if (findValueInArray("Job Type", ColumnName)) {
            grid.showColumn("JobClassType");
        }
        else {
            grid.hideColumn("JobClassType");
        }
    });

    //Expense Tab -  Columns hide show
    $(document).on("change", "#columnExpense", function (e) {
        var grid = $("#ManageExpenseGrid").data("kendoGrid");
        var ColumnName = $("#columnExpense").val();
        if (findValueInArray("Expense Type Name", ColumnName)) {
            grid.showColumn("ExpenseTypeName");
        }
        else {
            grid.hideColumn("ExpenseTypeName");
        }
        if (findValueInArray("Vendor Name", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Amount ($)", ColumnName)) {
            grid.showColumn("Amount");
        }
        else {
            grid.hideColumn("Amount");
        }
        if (findValueInArray("Source", ColumnName)) {
            grid.showColumn("Source");
        }
        else {
            grid.hideColumn("Source");
        }
        if (findValueInArray("Expense Date", ColumnName)) {
            grid.showColumn("ExpenseDate");
        }
        else {
            grid.hideColumn("ExpenseDate");
        }
        if (findValueInArray("Start Date", ColumnName)) {
            grid.showColumn("StartDate");
        }
        else {
            grid.hideColumn("StartDate");
        }
        if (findValueInArray("End Date", ColumnName)) {
            grid.showColumn("EndDate");
        }
        else {
            grid.hideColumn("EndDate");
        }
        if (findValueInArray("Note", ColumnName)) {
            grid.showColumn("Note");
        }
        else {
            grid.hideColumn("Note");
        }
        
    });

    //History Tab -  Columns hide show
    $(document).on("change", "#columnAssetHistory", function (e) {
        var grid = $("#ManageHistoryGrid").data("kendoGrid");
        var ColumnName = $("#columnAssetHistory").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("Date");
        }
        else {
            grid.hideColumn("Date");
        }
        if (findValueInArray("Time", ColumnName)) {
            grid.showColumn("Time");
        }
        else {
            grid.hideColumn("Time");
        }
        if (findValueInArray("Event", ColumnName)) {
            grid.showColumn("Event");
        }
        else {
            grid.hideColumn("Event");
        }
        if (findValueInArray("Assigned To", ColumnName)) {
            grid.showColumn("AssignedToName");
        }
        else {
            grid.hideColumn("AssignedToName");
        }
        if (findValueInArray("Asset Location", ColumnName)) {
            grid.showColumn("AssetLocationName");
        }
        else {
            grid.hideColumn("AssetLocationName");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("Status");
        }
        else {
            grid.hideColumn("Status");
        }
        if (findValueInArray("Notes", ColumnName)) {
            grid.showColumn("Notes");
        }
        else {
            grid.hideColumn("Notes");
        }
        if (findValueInArray("Action By", ColumnName)) {
            grid.showColumn("ActionByName");
        }
        else {
            grid.hideColumn("ActionByName");
        }
    });

    $("#ExpenseType").select2();
});

$("#columDetails").selectpicker({
    liveSearch: true
});

$("#columnDocument").selectpicker({
    liveSearch: true
});

$("#columnReservation").selectpicker({
    liveSearch: true
});

$("#columnIncome").selectpicker({
    liveSearch: true
});

$("#columnExpense").selectpicker({
    liveSearch: true
});

$("#columnAssetHistory").selectpicker({
    liveSearch: true
});



$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(function () {
    $("body").delegate('#datetimepicker1, #datetimepicker2, #datetimepicker3', "focusin", function () {
        $(this).datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });
});
$('#parentHorizontalTab').easyResponsiveTabs({
    type: 'default', //Types: default, vertical, accordion
    width: 'auto', //auto or any width like 600px
    fit: true, // 100% fit in a container
    tabidentify: 'hor_1', // The tab groups identifier
    activate: function (event) { // Callback function if tab is switched
        var $tab = $(this);
        var $info = $('#nested-tabInfo');
        var $name = $('span', $info);
        $name.text($tab.text());
        $info.show();
    }
});

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $('#fUpload').change(function () {
        $("#documents").prepend("");
        var fileInput = document.querySelector('input[type="file"]');
        fileCollection = Array.from(fileInput.files);
        var html = "";
        var files = $('#fUpload').prop("files");
        for (var i = 0; i < files.length; i++) {
            fdata.append("files", files[i]);
            html += '<div class="img-box mtp5"><a href ="#" onClick="removeDiv(this)" id=' + files[i].name + ' class="closeimg"><i class="fas fa-times"></i></a ><div class="file-img align-items-center d-table text-center w-100"><div class="d-table-cell align-middle"><i class="far fa-file-pdf"></i></div></div><div class="img-name" id=' + files[i].name + '>' + files[i].name + '</div></div>'
        }
        $("#documents").prepend(html);
    });

    $(document).on("click", "#tabDetails", function (e) {
        var _url = '/Manageasset/GetDetailGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblDetail').empty();
                $('#tblDetail').append(result);

                $(".dropdown-toggle").on("click", function () {
                    $(".inner").sortable();
                });

                AllManageTabgridLoadHideColumn('ManageAssetDetailGrid', 'ManageAssetDetailGrid');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });
    $(document).on("click", "#tabDocument", function (e) {
        var _url = '/Manageasset/GetDocumentGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblDocument').empty();
                $('#tblDocument').append(result);

                $(".dropdown-toggle").on("click", function () {
                    $(".inner").sortable();
                });

                AllManageTabgridLoadHideColumn('ManageAssetDocumentGrid', 'ManageDocumentGrid');

            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#tabIncome", function (e) {
        var _url = '/ManageAsset/GetIncomeGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblIncome').empty();
                $('#tblIncome').append(result);

                $(".dropdown-toggle").on("click", function () {
                    $(".inner").sortable();
                });

                AllManageTabgridLoadHideColumn('ManageAssetIncomeGrid', 'AssetTicketDetailsGrid');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#tabExpense", function (e) {
        var _url = '/Manageasset/GetExpenseGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblExpense').empty();
                $('#tblExpense').append(result);

                $(".dropdown-toggle").on("click", function () {
                    $(".inner").sortable();
                });

                AllManageTabgridLoadHideColumn('ManageAssetExpenseGrid', 'ManageExpenseGrid');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    $(document).on("click", "#tabReserve", function (e) {
        var _url = '/Manageasset/GetReservGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblReserve').empty();
                $('#tblReserve').append(result);


                $(".dropdown-toggle").on("click", function () {
                    $(".inner").sortable();
                });

                AllManageTabgridLoadHideColumn('ManageAssetReserveGrid', 'ManageResrveGrid');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#tabHistory", function (e) {
        var _url = '/Manageasset/GetHistoryGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblHistory').empty();
                $('#tblHistory').append(result);

                $(".dropdown-toggle").on("click", function () {
                    $(".inner").sortable();
                });

                AllManageTabgridLoadHideColumn('ManageAssetHistoryGrid', 'ManageHistoryGrid');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#tabMergeAsset", function (e) {
        var id = $("#Id").val();
        var _url = '/Manageasset/GetMergeAsset';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#divMergeAsset').empty();
                $('#divMergeAsset').html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#btnResrveAdd", function (e) {
        var id = $("#Id").val();
        var _url = '/Manageasset/AddReserve';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { id: id },
            success: function (result) {
                $("#StatusModel").modal('show');
                $("#StatusModel .modal-title").html("Add Reservation");

                $("#StatusModel .modal-body").html(result);

                $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                    format: 'MM/DD/YYYY'
                });

                $(".EmpName").hide();
                $(".EmpAsset").hide();
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#btnMergeParentAsset", function (e) {
        var id = $("#Id").val();
        $("#ParentChildModel").modal('show');
        $("#ParentChildModel .modal-body #RealationType").val(true);
        $("#ParentChildModel .modal-title").html("Link an Asset as Parent");
        var _url = '/ManageAsset/FillAsset?assetId=' + id;
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#ParentChildModel .txtAsset").empty();
                    $("#ParentChildModel .txtAsset").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#ParentChildModel .txtAsset").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
            }
        });
        //$("#ParentChildModel .txtAsset").select2();
    });

    $(document).on("click", "#btnMergeChildAsset", function (e) {
        var id = $("#Id").val();
        $("#ParentChildModel").modal('show');
        $("#ParentChildModel .modal-body #RealationType").val(false);
        $("#ParentChildModel .modal-title").html("Link an Asset as Child");
        var _url = '/ManageAsset/FillAsset?assetId=' + id;
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#ParentChildModel .txtAsset").empty();
                    $("#ParentChildModel .txtAsset").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#ParentChildModel .txtAsset").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
            }
        });
        //$("#ParentChildModel .txtAsset").select2();
    });

    $(document).on("click", "#btnSaveLink", function (e) {
        var data = new Object();
        data.AssignAssetId = $("#Id").val();
        data.AssignAssetIdMergeWith = $("#RealationAssetId").val();
        data.IsWantToMergeWithParent = $("#RealationType").val();
        data.IsTransactAsAwhole = $("#IsTransactAsAwhole").val();
        if ($("#RealationAssetId").val() != '') {
            var _url = '/Manageasset/MergeAssetToParentOrChild';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { request: data },
                success: function (res) {
                    $("#ParentChildModel").modal('hide');
                    if (res.Code == 200) {
                        ClearField();
                        $("#btnMergeParentAsset").show();
                        $("#btnMergeChildAsset").show();
                        $('#ManageMergeAssetGrid').data('kendoGrid').dataSource.read();
                        toastr.success(res.Message, "Success");
                        //$("#tabMergeAsset").trigger("click");

                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function (jqXHR) {
                    $("#ParentChildModel").modal('hide');
                },
                complete: function (jqXHR, status) {
                    $("#ParentChildModel").modal('hide');
                }
            });
        }
        else {
            toastr.info("Please select at least one Asset.", "info");
        }
    });

    $(document).on("change", "#IsTransactAsAwhole", function (e) {
        var id = $("#Id").val();
        var Status = this.checked;
        var _url = '/Manageasset/TransactStatus';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { status: Status, id: id },
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");

                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    $(document).on("change", "#ParentChildModel .txtAsset", function (e) {
        $("#ParentChildModel #RealationAssetId").val($(this).val());
    });

    $(document).on("click", "#btnAddDocument", function (e) {
        var id = $("#Id").val();
        var _url = '/Manageasset/AddDocument';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { id: id },
            success: function (result) {
                $("#StatusModel").modal('show');
                $("#StatusModel .modal-title").html("Add Document");

                $("#StatusModel .modal-body").html(result);

                $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                    format: 'MM/DD/YYYY'
                });
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("click", "#btnAddExpense", function (e) {
        var id = $("#Id").val();
        var _url = '/Manageasset/AddExpense';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { id: id },
            success: function (result) {
                $("#StatusModel").modal('show');
                $("#StatusModel .modal-title").html("Add Expense");

                $("#StatusModel .modal-body").html(result);

                $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                    format: 'MM/DD/YYYY'
                });
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $('input[type=radio][name=IsReserveForCustomer]').change(function () {
        if ($('input[name=IsReserveForCustomer]:checked').val() == "True") {
            $(".EmpName").hide();
            $(".EmpAsset").hide();
            $(".CusRep").show();
            $(".CusLoc").show();
        }
        else {
            $(".EmpName").show();
            $(".EmpAsset").show();
            $(".CusRep").hide();
            $(".CusLoc").hide();
        }
    });

    $(document).on("submit", "#formPhotos", function (e) {
        var id = $("#Id").val();
        PhotosValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    //var files = $('#fUpload').prop("files");
                    var i = 0;
                    for (i; i < fileCollection.length; i++) {
                        //var element = document.getElementById(files[i].name);
                        /*if (element != null) {*/
                        arr.push({ name: "AssetPhotoInfos[" + i + "].AssetPhotos", value: fileCollection[i], type: "file" });
                        /*}*/
                    }
                    arr.push({ name: "AssignAssetId", value: id, type: "text" });

                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "/ManageAsset/Edit?assetId=" + res.Data;
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });

    $(document).on("submit", "#formLeaseReserveAsset", function (e) {
        LeaseReserveAssetValidation();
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
                    $("#StatusModel").modal('hide');
                    $('#ManageResrveGrid').data('kendoGrid').dataSource.read();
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

    $(document).on("submit", "#formDocument", function (e) {
        DocValidation();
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
                    $("#StatusModel").modal('hide');
                    $('#ManageDocumentGrid').data('kendoGrid').dataSource.read();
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

    $(document).on("submit", "#formExpense", function (e) {
        ExpenseValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    arr.push({ name: "Id", value: $("#ExpenseId").val(), type: "file" });
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    $('#ManageExpenseGrid').data('kendoGrid').dataSource.read();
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

    $(document).on("change", "#Source", function (e) {
        if ($("#Source").prop("checked") == false) {
            $("#ExpenseDate").prop('disabled', true);
            $('.isRecurring').css('display', 'block');
            $('#StartDate').addClass('StartDate');
            $('#EndDate').addClass('EndDate');
            $('#FrequencyTypeId').addClass('FrequencyTypeId');
        }
        else {
            $('.isRecurring').css('display', 'none');
            $("#ExpenseDate").prop('disabled', false);
            $('#FrequencyTypeId').val('');
            $('#StartDate').removeClass('StartDate');
            $('#EndDate').removeClass('EndDate');
            $('#FrequencyTypeId').removeClass('FrequencyTypeId');
        }
    });

    $("#tabDetails").trigger("click");
});


function removeDiv(that, Id) {
    if (Id == undefined || Id == 0) {

        var fileInput = document.querySelector('input[type="file"]');
        fileCollection = Array.from(fileInput.files);
        var demo = fileCollection.filter(function (obj) {
            return obj.name !== that.id;;
        })
        fileCollection = demo;
        $(that).parent('div').remove();
        return;
    }
    if (confirm('Do you really want to delete this file?')) {
        $(that).parent('div').remove();
        var _url = '/ManageAsset/DeleteFile';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id },
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            }, or: function (err) {
                toastr.error(err, "Error");
            }
        });
    }
}

$(document).on("click", "#btnCancel", function (e) {
    $("#StatusModel").modal('hide');
});
$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTran() {
    var SearchText = document.getElementById('SearchText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamResTransport() {
    var SearchText = document.getElementById('SearchResrveText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamHistoryTransport() {
    var SearchText = document.getElementById('SearchHistoryText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamDocumentTransport() {
    var SearchText = document.getElementById('SearchDocumrntText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function showNote(data) {
    var Note = "";
    if (data != null && data != undefined) {
        if (data.Note != null && data.Note.length > 1)
            if (data.Note.length > 50)
                Note = data.Note.substring(0, 50) + ' <a href="javascript: void (0)" onClick="ViewNote(`'+data.Note+ '`,`' + data.ExpenseTypeName +'`)">...more</a>';
            else
                Note = data.Note;
    }
    return Note;
}

function ViewNote(note, name) {
    $("#ViewNote").modal('show');
    $("#ViewNote .modal-title .modal-title").text(name + " - Note");
    $("#ViewNote .modal-body #txtFullNote").val(note);
}

function ReadParamExpenseTransport() {
    var SearchText = document.getElementById('SearchExpenseText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamMergeAssetTransport() {
    var SearchText = document.getElementById('SearchMergeText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchDetail() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ManageAssetDetailGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchDetail();
    }
});

$("#SearchExpenseText").keypress(function (event) {
    if (event.which == 13) {
        ReadParamExpenseTransport();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ManageAssetDetailGrid");
}

function SearchResrve() {
    if (document.getElementById('SearchResrveText').value != null && document.getElementById('SearchResrveText').value.trim() != '') {
        $("#ManageResrveGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearExpenseSearch() {
    if (document.getElementById('SearchExpenseText').value != null && document.getElementById('SearchExpenseText').value.trim() != '') {
        $("#ManageExpenseGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearResrveSearch() {
    $("#SearchResrveText").val('');
    ClearAllFilters("ManageResrveGrid");
}

function SearchHistory() {
    if (document.getElementById('SearchHistoryText').value != null && document.getElementById('SearchHistoryText').value.trim() != '') {
        $("#ManageHistoryGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchHistoryText").keypress(function (event) {
    if (event.which == 13) {
        SearchHistory();
    }
});

function ClearHistorySearch() {
    $("#SearchHistoryText").val('');
    ClearAllFilters("ManageHistoryGrid");
}

function SearchDocument() {
    if (document.getElementById('SearchDocumrntText').value != null && document.getElementById('SearchDocumrntText').value.trim() != '') {
        $("#ManageDocumentGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchDocumrntText").keypress(function (event) {
    if (event.which == 13) {
        SearchDocument();
    }
});

function ClearDocumentSearch() {
    $("#SearchDocumrntText").val('');
    ClearAllFilters("ManageDocumentGrid");
}

$("#SearchMergeText").keypress(function (event) {
    if (event.which == 13) {
        SearchMerge();
    }
});

function SearchMerge() {
    if (document.getElementById('SearchMergeText').value != null && document.getElementById('SearchMergeText').value.trim() != '') {
        $("#ManageMergeAssetGrid").data("kendoGrid").dataSource.page(1);
    }
}



function ClearMergeSearch() {
    $("#SearchMergeText").val('');
    ClearAllFilters("ManageMergeAssetGrid");
}

//AutoComplate For Box Code
function autocomplateforbox(that) {
    var id = $("#Id").val();
    $("#txtAsset").autocomplete({
        maxShowItems: 5, // Make list height fit to 5 items when items are over 5.
        source: function (request, response) {
            var Code = $(that).val();
            var _url = '/ManageAsset/GetAsset?Serchcode=' + Code + "&id=" + id;
            $.ajax({
                url: _url,
                type: 'Get',
                success: function (data) {
                    if (data.Data.ListOfAssignAssetNo != undefined && data.Data.ListOfAssignAssetNo.length > 0) {
                        response($.map(data.Data.ListOfAssignAssetNo, function (item) {
                            return { lable: item.Value, value: item.Text }
                        }))
                    }
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    var err = eval("(" + XMLHttpRequest.responseText + ")");
                    alert(err.Message)
                },
                complete: function (jqXHR, status) {
                }
            });
        },
        select: function (event, ui) {
            event.preventDefault();
            $("#RealationAssetId").val(ui.item.lable);
            $(that).val(ui.item.value);

        },
        minLength: 3
    })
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

function LeaseReserveAssetValidation() {
    $("#formLeaseReserveAsset").validate({
        rules: {
            ReserveBeginsDate: { required: true },
            ReserveEndsDate: { required: true },
            ReserveTypeId: { required: true }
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

function DocValidation() {
    $("#formDocument").validate({
        rules: {
            DocumentTypeName: { required: true },
            DocumentTypeId: { required: true },
            ExpirationDate: { required: true },
            File: { required: true },
            Description: { required: true }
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

function ExpenseValidation() {
    $("#formExpense").validate({
        rules: {
            ExpenseType: { required: true },
            VendorId: { required: true },
            Amount: { required: true, min: 1 },
            ExpenseDate: { required: true }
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
    jQuery.validator.addClassRules("StartDate", {
        required: true,
    });
    jQuery.validator.addClassRules("EndDate", {
        required: true,
    });
    jQuery.validator.addClassRules("FrequencyTypeId", {
        required: true,
    });
}

function PhotosValidation() {
    $("#formPhotos").validate({
        rules: {
            fUpload: { required: true }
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

function DeleteDocument(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageAsset/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#ManageDocumentGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function DeleteExpense(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageAsset/DeleteExpense?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#ManageExpenseGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function EditExpense(expenseId) {
    var _url = '/Manageasset/EditExpense';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { expenseId: expenseId },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel .modal-title").html("Edit Expense");

            $("#StatusModel .modal-body").html(result);

            $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                format: 'MM/DD/YYYY'
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function onDataBound(arg) {
    var mainId = $("#Id").val();
    var grid = $("#ManageMergeAssetGrid").data("kendoGrid");
    var dataSource = grid.dataSource;
    var Data = dataSource._data;
    if (Data != undefined && Data != null) {
        for (var i = 0; i < Data.length; i++) {
            if (Data[i].AssignAssetId.toLowerCase() == mainId.toLowerCase()) {
                if (Data[i].Relation == 'Child') {
                    //Both Button Hide
                    $("#btnMergeParentAsset").hide();
                    $("#btnMergeChildAsset").hide();
                }
                else {
                    //Display only Child Button
                    $("#btnMergeParentAsset").hide();
                    $("#btnMergeChildAsset").show();
                }
            }
        }
    }
};

function ClearField() {
    $("#txtAsset").val('')
}

function UnlinkAsset(id) {
    var mainId = $("#Id").val();
    if (confirm('Are you sure, you want to unlink ?')) {
        var _url = "/ManageAsset/AssetUnlink";
        $.ajax({
            url: _url,
            data: { Id: id, assetId: mainId },
            success: function (response) {
                toastr.success(response.Message, "Success");
                $("#btnMergeParentAsset").show();
                $("#btnMergeChildAsset").show();
                $('#ManageMergeAssetGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}


function ReadParamAssetTicketDetails() {
    var SearchText = document.getElementById('SearchText').value;
    var id = $("#Id").val();
    return {
        id: id,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ClearIncomeSearch() {
    $("#SearchIncomeText").val('');
    ClearAllFilters("AssetTicketDetailsGrid");
}

function SearchIncome() {
    if (document.getElementById('SearchIncomeText').value != null && document.getElementById('SearchIncomeText').value.trim() != '') {
        $("#AssetTicketDetailsGrid").data("kendoGrid").dataSource.page(1);
    }
}

function AllManageTabgridLoadHideColumn(gridName, kendoGridName) {
    var _url = '/Common/GetGridViewColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        data: { gridName: gridName },
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $('#' + kendoGridName).data("kendoGrid");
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
                var grid = $('#' + kendoGridName).data("kendoGrid");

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

function ManageAssetDetailGridSaveColumn() {
    var grid = $("#ManageAssetDetailGrid").data("kendoGrid");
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
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName:'ManageAssetDetailGrid' , columnList: arr },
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

function ManageDocumentGridSaveColumn() {
    var grid = $("#ManageDocumentGrid").data("kendoGrid");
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
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: 'ManageAssetDocumentGrid', columnList: arr },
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

function ManageReserveGridSaveColumn() {
    var grid = $("#ManageResrveGrid").data("kendoGrid");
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
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: 'ManageAssetReserveGrid', columnList: arr },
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

function ManageIncomeGridSaveColumn() {
    var grid = $("#AssetTicketDetailsGrid").data("kendoGrid");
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
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: 'ManageAssetIncomeGrid', columnList: arr },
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

function ManageExpenseGridSaveColumn() {
    var grid = $("#ManageExpenseGrid").data("kendoGrid");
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
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: 'ManageAssetExpenseGrid', columnList: arr },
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

function ManageHistoryGridSaveColumn() {
    var grid = $("#ManageHistoryGrid").data("kendoGrid");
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
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: 'ManageAssetHistoryGrid', columnList: arr },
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


//Filter Dropdown
function DetailTabStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/GetDetailTabStatusFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DetailTabCustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/GetDetailTabCustomerFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DetailTabCustomerRepresenatativeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/GetDetailTabCustomerRepresenatativeFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DetailTabBranchLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/GetDetailTabBranchLocationFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DetailTabAssetLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/GetDetailTabAssetLocationFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DetailTabAssignedToFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/GetDetailTabAssignedToFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}


function DocumentTabFileTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/DocumentTabFileTypeFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DocumentTabFileNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/DocumentTabFileNameFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DocumentTabDocumentTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/DocumentTabDocumentTypeFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function DocumentTabAddedByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/DocumentTabAddedByFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}


function ReserveTabReserveTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ReserveTabReserveTypeFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ReserveTabCustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ReserveTabCustomerFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ReserveTabCustomerRepresentativeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ReserveTabCustomerRepresentativeFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ReserveTabBranchLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ReserveTabBranchLocationFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ReserveTabAssetLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ReserveTabAssetLocationFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ReserveTabAssignedToFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ReserveTabAssignedToFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}


function ExpenseTabExpenseTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ExpenseTabExpenseTypeFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ExpenseTabVendorNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ExpenseTabVendorNameFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function ExpenseTabSourceFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ExpenseTabSourceFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}


function HistoryTabEventFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/HistoryTabEventFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function HistoryTabAssignedToFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/HistoryTabAssignedToFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function HistoryTabAssetLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/HistoryTabAssetLocationFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function HistoryTabStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/HistoryTabStatusFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function HistoryTabActionByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/HistoryTabActionByFilter?assignAssetId=" + assignAssetId
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabJobTicketNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId +"&fieldName=TicketNo"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabCustomerNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=CustomerName"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabOrderedByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=OrderedBy"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabSupervisorFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=Supervisor"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabLeaseLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=LeaseLocation"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabAFEFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=AFE"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabBillingTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=BillingType"
            }
        },
        optionLabel: "--Select--"
    });
}

function IncomeTabClassTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var assignAssetId = $("#Id").val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/IncomeTabFilter?assignAssetId=" + assignAssetId + "&fieldName=ClassType"
            }
        },
        optionLabel: "--Select--"
    });
}

