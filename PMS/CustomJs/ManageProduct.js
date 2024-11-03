$(document).ready()
{
    ProductDetail_PartialView();
}

function InsertUpdateProduct() {

    var ProductID = $('#txtProductID').val();
    var ProductName = $('#txtproductname').val();
    var categoryId = $('#ddlcategory').val();
    var productCode = $('#txtproductcode').val();
    var alertquantity = $('#txtalertquantity').val();
    var quantity = $('#txtquantity').val();
    var salePrice = $('#txtSalePrice').val();
    var purchasePrice = $('#txtpurchasePrice').val();
    var discountprice = $('#txtdiscountprice').val();
    var CompanyId = $('#ddlcompany').val();
    var file = $("#file").get(0).files;
    var filename = $('input[type=file]').val().replace(/C:\\fakepath\\/i, '');
    if (filename == "" || filename == null) {
        filename = $('#txtimagename').val();
    }
    var color = $('input[name=color]:checked').val();
    var description = $('#txtdescription').val();
    var status = $('#ddlstatus').val();
    if ($('#txtproductname').val() == "") {
        $.notify('Enter Product Name', { position: "top center", className: "warn" });
    }
    else if ($('#ddlcategory').val() == "" || $('#ddlcategory').val() == 0) {
        $.notify('Select Category', { position: "top center", className: "warn" });
    }
    else if ($('#txtproductcode').val() == "") {
        $.notify('Enter Product Code', { position: "top center", className: "warn" });
    }
    else if ($('#txtalertquantity').val() == "") {
        $.notify('Enter Alert Quantity', { position: "top center", className: "warn" });
    }
    else if ($('input[name=color]:checked').length == "") {
        $.notify('Select Color', { position: "top center", className: "warn" });
    }
    else if ($('#txtdescription').val() == "") {
        $.notify('Enter Description', { position: "top center", className: "warn" });
    }
    else if ($('#ddlstatus').val() == "-1") {
        $.notify('Select Status', { position: "top center", className: "warn" });
    }
    else {
        $("#AddProduct").hide();
        $('.modal-backdrop').remove();
        var data = new FormData;
        data.append("ProductID", ProductID);
        data.append("ProductName", ProductName);
        data.append("CategoryID", categoryId);
        data.append("ProductCode", productCode);
        data.append("AlertQuantity", alertquantity);
        data.append("File", file[0]);
        data.append("FileName", filename);
        data.append("Color", color);
        data.append("Description", description);
        data.append("StatusID", status);

        data.append("Quantity", quantity);
        data.append("SalePrice", salePrice);
        data.append("PurchasePrice", purchasePrice); 
        data.append("Discount", discountprice);
        data.append("CompanyId", CompanyId);
        $.ajax({
            url: "/ManageProduct/AddProduct",
            data: JSON.stringify({
            }),
            type: "POST",
            data: data,
            contentType: false,
            processData: false
        }).done(function (data) {
            if (data.Success == true) {
                $response = JSON.parse(data.Response);
                if ($response.pFlag == "1") {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "success" });
                }
                else {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "error" });
                }
            }
            ProductDetail_PartialView();
            ClearPrdouctFeilds();
        });
    }
}

function ProductDetail_PartialView() {
    var Status = 0;
    $.ajax({
        url: "/ManageProduct/ProductDetail_PartialView",
        data: JSON.stringify({
            StatusID: Status
        }),
        type: "POST",
        dataType: "html",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#ProductDetail_PartialView').empty().html(data);
    });
    $(document).ajaxStop(function () {
        $('#loading-image').hide();
    });
}

$(document).on('click', '.EditProduct', function (event) {
    ClearPrdouctFeilds();
    $('#txtProductID').val($(this).attr('data-ProductID')); 
    $('#ddlcategory').val($(this).attr('data-categoryid'));
    var id = $(this).attr('data-companyid');
    $('#ddlcompany').val($(this).attr('data-companyid'));
    $('#txtproductname').val($(this).attr('data-ProductName'));
    $('#txtproductcode').val($(this).attr('data-Code')); 
    //$('#txtquantity').val($(this).attr('data-AlertQuantity')); 
    $('#txtquantity').val($(this).attr('data-Quantity'));
    $('#txtSalePrice').val($(this).attr('data-SalePrice'));
    $('#txtpurchasePrice').val($(this).attr('data-PurchasePrice'));
    $('#txtdiscountprice').val($(this).attr('data-Discount')); 
    $('#txtimagename').val($(this).attr('data-Image'));
    $('input[name=color][value=' + $(this).attr('data-Color') + ']').prop('checked', true);
    $('#txtdescription').val($(this).attr('data-description'));
    $('#ddlstatus').val($(this).attr('data-Status-Id'));
});
$(document).on('click', '.open-modalimage', function (event) {
    console.log("clicked");
    var DocumentPath = $(this).attr('data-image');
    $("#showimg").attr("src", DocumentPath);
});

function ClearPrdouctFeilds() {
    $('#txtProductId').val("0");
    $('#txtproductname').val(null);
    $('input[type=file]').val(null);
    $('#txtimagename').val(null);
    $('#txtdescription').val(null);
    $('#ddlstatus').val(-1);
    $('#txtpurchasePrice').val(null);
    $('#txtSalePrice').val(null);
    $('#ddlcategory').val(null);
    $('#txtproductcode').val(null);
    $('#txtdiscountprice').val(null);
    $('#txtquantity').val(null);
    $('#txtalertquantity').val(null);
    $('input:radio[name=color]').each(function () { $(this).prop('checked', false); });
}
