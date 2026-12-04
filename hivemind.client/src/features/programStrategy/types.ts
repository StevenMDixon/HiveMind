export interface ProgramStrategy {
    id: number;
    name: string;
    advancedDays: number;
    active: boolean;
    lastScheduleDate: string;
    programStrategyItems?: ProgramStrategyLineup[];
    programStrategyEvents?: ProgramStrategyEvent[];
    programStrategyRotations?: ProgramStrategyRotation[];
}

export interface ProgramStrategyLineup {
    id: number,
    programStrategyId: number,
    lineUpId: number,
    selectionOption: string,
    selectionType: number
}

export interface ProgramStrategyEvent {
    id: number,
    programStrategyId: number,
    name: string,
    queryId: number,
    promoDays: number,
    eventDate: string
}

export interface Lineup {
    id: number;
    name: string;
}

export interface Query {
    id: number;
    name: string;
}

export interface ProgramStrategyRotation {
    id: number;
    name: string;
    programStrategyId: number;
    showId: number;
    season: number;
    startDate: string;
    recurrence: number;
    interval: number;
}