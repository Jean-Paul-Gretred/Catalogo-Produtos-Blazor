window.blazorTime = {
    getTzOffset: () => new Date().getTimezoneOffset()
};
window.blazorDate = {
    getClientDate: () => {
        return new Date().toISOString();
    }
};
window.setClientDate = function () {
    const el = document.getElementById('dataCliente');
    if (!el) return true;

    const d = new Date();

    const pad = (n) => String(Math.floor(Math.abs(n))).padStart(2, '0');

    const year = d.getFullYear();
    const month = pad(d.getMonth() + 1);
    const day = pad(d.getDate());
    const hour = pad(d.getHours());
    const minute = pad(d.getMinutes());
    const second = pad(d.getSeconds());

    const offsetMin = -d.getTimezoneOffset(); // ex.: Brasil = -180 => envia -03:00
    const sign = offsetMin >= 0 ? '+' : '-';
    const offHour = pad(offsetMin / 60);
    const offMin = pad(offsetMin % 60);

    el.value = `${year}-${month}-${day}T${hour}:${minute}:${second}${sign}${offHour}:${offMin}`;
    return true;
};