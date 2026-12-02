mergeInto(LibraryManager.library, {
    StopaBrowserValue: function (field) {
        switch (field) {
            case 0: return window.innerWidth;
            case 1: return window.innerHeight;
            case 2: return -new Date().getTimezoneOffset();
            case 3: return navigator.maxTouchPoints > 0 ? 1 : 0;
            default: return 0;
        }
    },

    StopaDownloadReport: function (contents, name) {
        try {
            var blob = new Blob([UTF8ToString(contents)], { type: 'application/json' });
            var url = URL.createObjectURL(blob);
            var link = document.createElement('a');
            link.href = url;
            link.download = UTF8ToString(name);
            document.body.appendChild(link);
            try {
                link.click();
            } finally {
                link.remove();
                setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
            }
            return 1;
        } catch (error) {
            return 0;
        }
    }
});
