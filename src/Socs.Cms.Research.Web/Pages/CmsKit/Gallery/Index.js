$(function () {
    var l = abp.localization.getResource('Research');
    var createModal = new abp.ModalManager({
        viewUrl: abp.appPath + 'CmsKit/Gallery/CreateModal'
    });

    var galleryService = socs.cms.research.galleries.gallery;
    var dataTable = $("#GalleriesTable").DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(galleryService.getAll),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('Research.GalleryImage.Edit'),
                                    action: function (data) {
                                        editModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('Research.GalleryImage.Delete'),
                                    confirmMessage: function (data) {
                                        return l('ImageDeletionConfirmationMessage', data.record.name);
                                    },
                                    action: function (data) {
                                        cmsKitDemo.services.imageGallery
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.info(l('SuccessfullyDeleted'));
                                                dataTable.ajax.reload();
                                            });
                                    }
                                }
                            ]
                    }
                },
                {
                    title: l("Title"),
                    data: "title"
                },
                {
                    title: l("Description"),
                    data: "description"
                },
                {
                    title: l("CreationTime"),
                    data: "creationTime",
                    dataFormat: "datetime"
                }
            ]
        })
    );

    createModal.onResult(function () {
        dataTable.ajax.reload();
    });

    $('#NewGalleryButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});