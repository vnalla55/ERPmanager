var fdata = new FormData();
var fileCollection = new Array;


$(document).ready(function () {
    //$(".next-two, .sttwo").click(function () {
    //    $(".step-one").slideUp();
    //    $(".step-two").slideDown();

    //    $(".stone").addClass("completed");

    //    $(".sttwo").removeClass("disabled");
    //    $(".sttwo").addClass("current");
    //    $(".sttwo").removeClass("completed");
    //});

    $(".stone, .back-one").click(function () {
        $(".step-two").slideUp();
        $(".step-one").slideDown();

        $(".sttwo").removeClass("current");
        $(".sttwo").addClass("completed");

        $(".stone").addClass("current");
        $(".stone").removeClass("completed");
    });

    $('#assetDetailViewTab').easyResponsiveTabs({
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

    $(document).on("click", "#tabDetails", function (e) {
        var _url = '/Manageasset/GetDetailGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblDetail').empty();
                $('#tblDetail').append(result);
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

    $(document).on("change", "#AssetCategoryId", function (e) {
        var aseetid = $(this).val();
        if (aseetid == '' || aseetid == undefined) {
            ////$("#ItemClassId").empty();
            ////$("#ItemClassId").append("<option value>-- Select --</option>");
            $("#ItemCodeId").empty();
            $("#ItemCodeId").append("<option value>-- Select --</option>");
            $('#lblitem').text('');
            return;
        }

        var _url = '/ManageAsset/FillItemCode?assetCategoryId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    //$('#lblitemclass').text(response.Data.ItemClass == null ? "" : response.Data.ItemClass);
                    $('#lblitem').text(response.Data.ItemCategory == null ? "" : response.Data.ItemCategory);
                    ////$("#ItemClassId").empty();
                    ////$("#ItemClassId").append("<option value>-- Select --</option>");
                    ////if (response.Data.ListOfItemClass.length > 0) {
                    ////    for (var i = 0; i < response.Data.ListOfItemClass.length; i++) {
                    ////        $("#ItemClassId").append("<option value='" + response.Data.ListOfItemClass[i].Value + "'>" + response.Data.ListOfItemClass[i].Text + "</option>");
                    ////    }
                    ////}
                }
            },
            error: function () {
            }
        });

    });

    $(document).on("change", "#ItemClassId", function (e) {
        var itemClassId = $(this).val();
        if (itemClassId == '' || itemClassId == undefined) {
            $("#ItemCodeId").empty();
            $("#ItemCodeId").append("<option value>-- Select --</option>");
            //$('#lblitemclass').text('');
        }
        var _url = '/Customer/FillItem?itemClassId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#ItemCodeId").empty();
                    $("#ItemCodeId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#ItemCodeId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                    //$('#lblitemclass').text($("#ItemClassId option:selected").text());
                    //ItemClassId
                }
            },
            error: function () {
            }
        });

    });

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

    $(document).on("submit", "#formAddAsset", function (e) {
        AddAssetValidation();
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
                    toastr.success(res.Message, "Success");
                    var _url = "/ManageAsset/ManageAssetDetails?assetId=" + res.Data;
                    /*var _url = "/ManageAsset/Edit?assetId=" + res.Data;*/
                    $("#Id").val(res.Data);
                    $.ajax({
                        url: _url,
                        success: function (response) {
                            if (response != null) {

                                $('#AssignAssetNo').text(response.AssignAssetNo);
                                $('#APurchaseDate').text(response.PurchaseDate);
                                $('#ACost').text(response.Cost);
                                $('#AMake').text(response.Make);
                                $('#AModel').text(response.Model == null ? "" : response.Model);
                                $('#BranchLocationName').text(response.BranchLocationName == null ? "" : response.BranchLocationName);
                                $('#AssetLocationName').text(response.AssetLocationName == null ? "" : response.AssetLocationName);
                                $('#AssetCategoryName').text(response.AssetCategoryName);
                                $('#DepartmentName').text(response.DepartmentName);
                                $('#AssignedToName').text(response.AssignedToName);
                                $('#Status').text(response.Status);

                                $("#tabDetails").trigger("click");

                                stepnexttwo();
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

    $(document).on("submit", "#formPhotos", function (e) {
        var id = $("#Id").val();
        APhotosValidation();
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
                    stepnexttwo();
                    window.location.href = "/ManageAsset/manageasset/addasset#assetDetailViewTab2";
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

    $(document).on("submit", "#formDocument", function (e) {
        ADocValidation();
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

    $(document).on("change", "#ParentChildModel .txtAsset", function (e) {
        $("#ParentChildModel #RealationAssetId").val($(this).val());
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
});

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

function ReadParamMergeAssetTransport() {
    var SearchText = document.getElementById('SearchMergeText').value;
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

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ManageAssetDetailGrid");
}

function SearchResrve() {
    if (document.getElementById('SearchResrveText').value != null && document.getElementById('SearchResrveText').value.trim() != '') {
        $("#ManageResrveGrid").data("kendoGrid").dataSource.page(1);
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

function stepnexttwo() {
    $(".step-one").slideUp();
    $(".step-two").slideDown();

    $(".stone").addClass("completed");

    $(".sttwo").removeClass("disabled");
    $(".sttwo").addClass("current");
    $(".sttwo").removeClass("completed");
}

function AddAssetValidation() {
    $("#formAddAsset").validate({
        rules: {
            AssetCategoryId: { required: true },
            ItemCodeId: { required: true },
            ItemClassId: { required: true },
            BillableAsset: { required: true },
            AssignTo: { required: true },
            Cost: { required: true },
            //DepartmentId: { required: true },
            Make: { maxlength: 150 },
            Model: { maxlength: 150 },
            SerialNoOrVin: { maxlength: 200 },
            Warranty: { maxlength: 250 },
            PurchasedFrom: { maxlength: 200 },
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

//////////////////// PHOTOS /////////////////////


function APhotosValidation() {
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

//////////////////// PHOTOS /////////////////////

//////////////////// DOCUMENT /////////////////////

function ADocValidation() {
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

//////////////////// DOCUMENT /////////////////////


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

function ClearField() {
    $("#txtAsset").val('')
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