$(document).ready(function () {
    SaleDropDown();
    CustomerDropDown();
    SaleDetail_PartialView(0);
    BindCartEvents();
});

function SaleDropDown() {
    $.ajax({
        url: "/ManageSaleReturn/GetSaleDropdown",
        type: "POST",
        dataType: "json",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        var $response = data.Sales;
        $('#ddlSale').empty().append($('<option>', { value: 0 }).text('Select Sale'));
        for (var i = 0; i < $response.length; i++) {
            $('#ddlSale').append($('<option>', { value: $response[i].SaleID }).text($response[i].ReciptNo + ' - ' + $response[i].CustomerName));
        }
        $('#ddlSale').val("0");
    });
}

$(document).on('change', '#ddlSale', function () {
    var saleId = $(this).val();
    $('#txtSaleReturnId').val(0);
    SaleDetail_PartialView(saleId);
});

function CustomerDropDown() {
    $.ajax({
        url: "/ManageSaleReturn/GetCustomerDropdown",
        type: "POST",
        dataType: "json",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        var $response = data.Customers;
        $('#ddlCustomer').empty().append($('<option>', { value: 0 }).text('Select Customer'));
        for (var i = 0; i < $response.length; i++) {
            $('#ddlCustomer').append($('<option>', { value: $response[i].PartyID }).text($response[i].PartyFullName));
        }
        $('#ddlCustomer').val("0");
    });
}

function SaleDetail_PartialView(SaleID) {
    $('#loading-image').show();
    $('#btnCreateReturn').prop('disabled', true);
    $.ajax({
        url: "/ManageSaleReturn/SaleDetail_PartialView",
        data: JSON.stringify({ SaleID: SaleID }),
        type: "POST",
        dataType: 'html',
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#SaleDetail_PartialView').empty().html(data);
        RecalculateTotals();
        $('#loading-image').hide();
    });
}

// Live qty validation + row/grand total recalculation
function BindCartEvents() {
    $(document).on('input', '.qty', function () {
        var row = $(this).closest('tr');
        var max = parseFloat(row.data('maxqty')) || 0;
        var price = parseFloat(row.data('saleprice')) || 0;
        var qty = parseFloat($(this).val());

        if (isNaN(qty) || qty < 0) qty = 0;
        if (qty > max) {
            qty = max;
            $(this).val(max);
        }

        row.find('.NetTotal').text((qty * price).toFixed(2));
        RecalculateTotals();
    });
}

function RecalculateTotals() {
    var subTotal = 0;
    var anyQty = false;

    $('#TableSaleReturnCart tbody tr.SaleReturnDetailRow').each(function () {
        var qty = parseFloat($(this).find('.qty').val()) || 0;
        if (qty > 0) anyQty = true;
        subTotal += parseFloat($(this).find('.NetTotal').text()) || 0;
    });

    $('#lblSubTotal').text(subTotal.toFixed(2));
    $('#lblTotal').text(subTotal.toFixed(2)); // no separate tax/discount on returns for now
    $('#btnCreateReturn').prop('disabled', !(anyQty && $('#ddlSale').val() != "0"));
}

$('#btnCreateReturn').on('click', function () {
    var myobjlist = [];
    var itemCount = 0;

    $('#TableSaleReturnCart tbody tr.SaleReturnDetailRow').each(function () {
        var qty = $(this).find('.qty').val();
        if (parseFloat(qty) > 0) {
            myobjlist.push({
                SaleDetailId: $(this).data('saledetailid'),
                ProductID: $(this).data('productid'),
                Quantity: qty,
                Price: $(this).data('saleprice'),
                NetTotal: $(this).find('.NetTotal').text()
            });
            itemCount++;
        }
    });

    if (itemCount === 0) {
        alert('Please enter a return quantity for at least one item.');
        return;
    }

    var saleId = $('#ddlSale').val();
    if (!saleId || saleId === "0") {
        alert('Please select a sale.');
        return;
    }

    $('#btnCreateReturn').prop('disabled', true);

    $.ajax({
        url: "/ManageSaleReturn/AddSaleReturn",
        data: JSON.stringify({
            SaleReturnID: $('#txtSaleReturnId').val(),
            SaleID: saleId,
            CustomerID: $('#ddlCustomer').val(),
            TotalItems: itemCount,
            SubTotal: parseFloat($('#lblSubTotal').text()) || 0,
            Total: parseFloat($('#lblTotal').text()) || 0,
            SaleReturnDetailList: myobjlist
        }),
        type: "POST",
        dataType: "json",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        if (data.Success) {
            alert('Return processed successfully. Return No: ' + data.ReturnNo);
            $('#txtSaleReturnId').val(data.ReturnId);
            SaleDetail_PartialView(saleId); // refresh remaining quantities
        } else {
            alert(data.ErrorMessage || 'Failed to process the return.');
            $('#btnCreateReturn').prop('disabled', false);
        }
    }).fail(function () {
        alert('An error occurred while processing the return.');
        $('#btnCreateReturn').prop('disabled', false);
    });
});