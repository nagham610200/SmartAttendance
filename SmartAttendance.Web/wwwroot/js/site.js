// QR Scanner
const qrReader = document.getElementById('qr-reader');
if (qrReader) {
    function onScanSuccess(decodedText, decodedResult) {
        alert(`QR Code detected: ${decodedText}`);
        // هنا ممكن بعدين تضيفي POST للـ API لتسجيل الحضور
    }

    const html5QrcodeScanner = new Html5Qrcode("qr-reader");
    html5QrcodeScanner.start(
        { facingMode: "environment" },
        { fps: 10, qrbox: 250 },
        onScanSuccess
    );
}
