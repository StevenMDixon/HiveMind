export const batchKeys = {
    all: ['batches'] as const,

    lists: () => [...batchKeys.all, 'list'] as const,

    list: (filters?: { active?: boolean }) =>
        [...batchKeys.lists(), filters] as const,

    details: () => [...batchKeys.all, 'detail'] as const,

    detail: (id: number) =>
        [...batchKeys.details(), id] as const,
};

export const resultKeys = {
    all: ['batch-results'] as const,

    lists: () => [...resultKeys.all, 'list'] as const,

    list: (filters?: { active?: boolean }) =>
        [...resultKeys.lists(), filters] as const,

    details: () => [...resultKeys.all, 'detail'] as const,

    detail: (id: number) =>
        [...resultKeys.details(), id] as const,
}