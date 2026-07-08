$(document).ready(function () {
    SaleDropDown();
    CustomerDropDown();
    SaleDetail_PartialView(0);
});

function SaleDropDown() {
    $.ajax({
        url: "/ManageSaleReturn/GetSaleDropdown",
        type: "POST",
        dataType: "json",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        var $response = data.Sales;
        $('#ddlSale').append($('<option>', { value: 0 }).text('Select Sale'));
        for (var i = 0; i < $response.length; i++) {
            $('#ddlSale').append($('<option>', { value: $response[i].SaleID }).text($response[i].ReciptNo + ' - ' + $response[i].CustomerName));
        }
        $('#ddlSale').val("0");
        $('#ddlSale').change(function () {
            var saleId = $(this).val();
            SaleDetail_PartialView(saleId);
        });
    });
}

function CustomerDropDown() {
    $.ajax({
        url: "/ManageSaleReturn/GetCustomerDropdown",
        type: "POST",
        dataType: "json",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        var $response = data.Customers;
        $('#ddlCustomer').append($('<option>', { value: 0 }).text('Select Customer'));
        for (var i = 0; i < $response.length; i++) {
            $('#ddlCustomer').append($('<option>', { value: $response[i].PartyID }).text($response[i].PartyFullName));
        }
        $('#ddlCustomer').val("0");
    });
}

function SaleDetail_PartialView(SaleID) {
    $('#loading-image').show();
    $.ajax({
        url: "/ManageSaleReturn/SaleDetail_PartialView",
        data: JSON.stringify({ SaleID: SaleID }),
        type: "POST",
        dataType: 'html',
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#SaleDetail_PartialView').empty().html(data);
        $('#loading-image').hide();
    });
}

$('#btnCreateReturn').on('click', function () {
    var myobjlist = [];
    $('#TableSaleReturnCart tbody tr.SaleReturnDetailRow').each(function () {
        var detail = {};
        detail.SaleDetailId = $(this).attr('data-SaleDetailID');
        detail.ProductID = $(this).attr('data-productid');
        detail.Quantity = $(this).find('.qty').val();
        detail.Price = $(this).attr('data-SalePrice');
        detail.NetTotal = $(this).find('.NetTotal').text();
        myobjlist.push(detail);
    });

    $.ajax({
        url: "/ManageSaleReturn/AddSaleReturn",
        data: JSON.stringify({
            SaleReturnID: $('#txtSaleReturnId').val(),
            SaleID: $('#ddlSale').val(),
            CustomerID: $('#ddlCustomer').val(),
            TotalItems: $('#TableSaleReturnCart tbody tr.SaleReturnDetailRow').length,
            SubTotal: 0,
            Total: 0,
            SaleReturnDetailList: myobjlist
        }),
        type: "POST",
        dataType: "json",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        if (data.Success) {
            var response = JSON.parse(data.Response);
            if (response[0].pFlag == "1") {
                alert(response[0].pFlag_Desc);
                $('#txtSaleReturnId').val(response[0].transactionId);
            } else {
                alert(response[0].pFlag_Desc);
            }
        }
    });
});
