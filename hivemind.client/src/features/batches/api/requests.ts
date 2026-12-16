import type PaginatedDataResponse from '@/utilities/PaginatedData';
import { type Batches, type BatchResults } from '../types';
import type { ProgramStrategy } from '@/features/programStrategy/types';
import { toEnumOptions } from "@/utilities/FormOptionsMapper";
import type { EnumOptionsObj } from '@/components/FormFields';

export const getBatches = async (): Promise<Batches[]> => {
    const response = await fetch('/api/scheduler/batches');

    if (response.ok) {
        const data = await response.json();
        return data.batches;
    }

    throw new Error(`Failed to fetch batches: ${response.status} ${response.statusText}`);
}

export const searchBatches = async (page: number, count: number): Promise<PaginatedDataResponse<Batches>> => {
    let url = `/api/scheduler/batches?page=${page}&count=${count}`;

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Failed to fetch media: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return {data: data.batches, dataCount: data.totalCount} as PaginatedDataResponse<Batches>;
};

export const searchResults= async (page: number, count: number): Promise<PaginatedDataResponse<BatchResults>> => {
    let url = `/api/scheduler/batch-results?page=${page}&count=${count}`;
    
    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Failed to fetch media: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return {data: data.batchResults, dataCount: data.totalCount} as PaginatedDataResponse<BatchResults>;
};

export const createBatch = async (batchInputs: Batches) => {
    let { startDate, endDate, programStrategyId } = batchInputs;

    if (!(startDate instanceof Date)) {
        startDate = new Date(startDate);
    }
    if (!(endDate instanceof Date)) {
        endDate = new Date(endDate);
    }

    const localStartDate = startDate.toLocaleString('sv-SE').replace(' ', 'T').split('T')[0];
    const localEndDate = endDate.toLocaleString('sv-SE').replace(' ', 'T').split('T')[0];

    const response = await fetch('/api/scheduler/batches', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({programStrategyId, startDate: localStartDate, endDate: localEndDate})
    });

    if (!response.ok) {
        throw new Error(`Failed to create batch: ${response.status} ${response.statusText}`);
    }

    return response;
};

export const getAvailableProgramStrategies = async (): Promise<EnumOptionsObj>  => {
    const response = await fetch('/api/strategies');
    if (response.ok) {
        const data = await response.json();
        data.strategies = data.strategies.filter((strategy: ProgramStrategy) => strategy.active);
        const results = toEnumOptions(data.strategies as ProgramStrategy[], "id", "name");
        return results;
    }

    throw new Error(`Failed to fetch strategies: ${response.status} ${response.statusText}`);
};

export const getSchedulerStatus = async () => {
    const response = await fetch('/api/scheduler-status');
    if (response.ok) {
        const data = await response.json();
        return data
    }
    
    throw new Error(`Failed to fetch scheduler status: ${response.status} ${response.statusText}`);
}

export const getResultsJson = async (id: number) => {
    const response = await fetch(`/api/scheduler/result/${id}`);
    if (!response.ok) {
        throw new Error(`Failed to fetch results JSON: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    if(data && data.length > 0) {
        console.log(data[0]['scheduleJson'])
        return JSON.parse(data[0]['scheduleJson']);
    }

    throw new Error(`No schedule JSON found for result ID: ${id}`);
}