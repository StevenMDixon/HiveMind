export interface Batches {
    id: number;
    programStrategyId: number;
    startDate: Date;
    endDate: Date;
    status: number;
}

export interface BatchResults {
    id: number;
    programStrategyId: number;
    date: Date;
    filePath: string;
}