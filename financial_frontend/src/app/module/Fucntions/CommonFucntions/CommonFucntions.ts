export  var  statusOptions = [
        { label: 'Pending', value: 'PENDING' },
        { label: 'Approved', value: 'APPROVED' },
        { label: 'Rejected', value: 'REJECTED' }
    ];

    

    export const statusMap: Record<string, { label: string; color: string }> = {
    PENDING: { label: 'Pending', color: 'text-orange-500' },
    APPROVED: { label: 'Approved', color: 'text-green-600' },
    REJECTED: { label: 'Rejected', color: 'text-red-600' },
    WAITING_FOR_YC: { label: 'Waiting for YC Approval', color: 'text-orange-500' },
    WAITING_FOR_DGM: { label: 'Waiting for DGM Approval', color: 'text-orange-500' },
    FULLY_APPROVED: { label: 'Fully Approved', color: 'text-green-600' }
};
