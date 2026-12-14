export const BackgroundServiceState = {
    Idle: 0,
    Running: 1,
    Failed: 2,
    Completed: 3
} as const;

export type BackgroundServiceState = typeof BackgroundServiceState[keyof typeof BackgroundServiceState];

export interface BackgroundServiceStatus {
    itemId: string | null;
    itemName: string | null;
    state: BackgroundServiceState;
    message: string | null;
    progress: number | null;
    updatedAt: string;
}