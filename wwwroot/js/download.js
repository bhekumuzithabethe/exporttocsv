    window.downloadCSV = {
        downloadFile: function (filename, base64) {
            console.log("JS: downloadFile() called");
            console.log("JS: filename =", filename);
            console.log("JS: base64 length =", base64.length);

            try {
                console.log("JS: Creating download link...");
                const link = document.createElement('a');
                link.download = filename;
                link.href = "data:text/csv;base64," + base64;

                console.log("JS: Appending link to DOM...");
                document.body.appendChild(link);

                console.log("JS: Triggering click...");
                link.click();

                console.log("JS: Removing link from DOM...");
                document.body.removeChild(link);

                console.log("JS: Download complete.");
            }
            catch (err) {
                console.error("JS ERROR:", err);
            }
        },
        downloadFile: function(filename, content) {
        const blob = new Blob([content], {
            type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        });

        const url = URL.createObjectURL(blob);

        const a = document.createElement("a");
        a.href = url;
        a.download = filename;
        a.click();

        URL.revokeObjectURL(url);
    }

    };
