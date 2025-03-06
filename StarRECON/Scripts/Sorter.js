function sortTable(table, order, col) {
    var asc = order === 'asc',
        tbody = table.find('tbody');

    tbody.find('tr').sort(function (a, b) {
        if ($(a).parent().children().index($(a)) != 0) {
            if (asc) {
                return $('td:nth-child(' + (col + 1) + ')', a).text().localeCompare($('td:nth-child(' + (col + 1) + ')', b).text());
            } else {
                return $('td:nth-child(' + (col + 1) + ')', b).text().localeCompare($('td:nth-child(' + (col + 1) + ')', a).text());
            }
        }
    }).appendTo(tbody);
}