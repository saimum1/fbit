export function computeAging(createdDate: string, repairEndTime?: string): string {
    if (!createdDate) {
        return '';
    }

    const start = new Date(createdDate).getTime();
    const end = repairEndTime ? new Date(repairEndTime).getTime() : Date.now();

    const diffMs = Math.max(end - start, 0);

    const years = Math.floor(diffMs / (1000 * 60 * 60 * 24 * 365));
    const days = Math.floor((diffMs % (1000 * 60 * 60 * 24 * 365)) / (1000 * 60 * 60 * 24));
    const hours = Math.floor((diffMs % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
    const minutes = Math.floor((diffMs % (1000 * 60 * 60)) / (1000 * 60));

    const parts = [];
    if (years) parts.push(`${years}y`);
    if (days) parts.push(`${days}d`);
    if (hours) parts.push(`${hours}h`);
    if (minutes) parts.push(`${minutes}m`);

    return parts.join(' ');
}