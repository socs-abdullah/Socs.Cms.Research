$(function () {
    var l = abp.localization.getResource('Research');
    var createModal = new abp.ModalManager({
        viewUrl: abp.appPath + 'CmsKit/Fixture/CreateModal'
    });

    var fixtureService = socs.cms.research.fixtures.fixture;
    var dataTable = $("#FixturesTable").DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(fixtureService.getList),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('Research.Fixture.Edit'),
                                    action: function (data) {
                                        editModal.open({id: data.record.id});
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('Research.Fixture.Delete'),
                                    confirmMessage: function (data) {
                                        return l('FixtureDeletionConfirmationMessage', data.record.name);
                                    },
                                    action: function (data) {
                                        fixtureService
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.info(l('SuccessfullyDeleted'));
                                                dataTable.ajax.reload();
                                            });
                                    }
                                },
                                {
                                    text: l('CopyWidgetCode'),
                                    action: function (data) {
                                        var sampleTextarea = document.createElement("textarea");
                                        document.body.appendChild(sampleTextarea);
                                        sampleTextarea.value = "[Widget Type=\"Fixture\" Code=\"" + data.record.code + "\"]";
                                        sampleTextarea.select();
                                        document.execCommand("copy");
                                        document.body.removeChild(sampleTextarea);

                                        abp.notify.success(l('CopiedWidgetCode'));
                                    }
                                },
                            ]
                    }
                },
                {
                    text: l('Name'),
                    data: "name"
                },
                {
                    text: l("Team A"),
                    data: "teamAName"
                },
                {
                    text: l("Team B"),
                    data: "teamBName"
                },
                {
                    text: l("Location"),
                    data: "location"
                },
                {
                    text: l("Stadium"),
                    data: "stadium"
                },
                {
                    text: l("Date"),
                    data: "matchDate"
                }
            ]
        })
    );
    
    createModal.onResult(function () {
        dataTable.ajax.reload();
    });

    $('#NewFixtureButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
   
});