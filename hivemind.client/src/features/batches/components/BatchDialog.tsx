import { type CustomFormField, type EnumOptionsObj } from '@/components/FormFields';
import CustomDialog from '@/components/Dialog';

import type { Batches } from '../types';

interface NewBatchFormProps {
    createBatch: (a: Batches) => void;
    availablePrograms?: EnumOptionsObj;
}

const BatchCreateDialog = ({ createBatch, availablePrograms }: NewBatchFormProps) => {
    const batchDefault = { id: 0, programStrategyId: 0, startDate: new Date(), endDate: new Date(), status: 0 } as Batches;

    const fields = [
        { name: 'programStrategyId', display: "Program Strategy", type: "Select", initialValue: batchDefault.programStrategyId, required: true, options: availablePrograms },
        { name: 'startDate', display: "Start Date", type: "Date", initialValue: batchDefault.startDate, required: true },
        { name: 'endDate', display: "End Date", type: "Date", initialValue: batchDefault.endDate, required: true }
    ] as CustomFormField[];

    return (
        <CustomDialog buttonText= "Create Batch" title = "Create Batch" save = { createBatch } fields = { fields } initialValue = { batchDefault } />
    )
}

export default BatchCreateDialog;