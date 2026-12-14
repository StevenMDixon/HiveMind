import { getAvailableProgramStrategies, getResultsJson, getSchedulerStatus, searchBatches, searchResults } from "./requests";
import { batchKeys, resultKeys } from "./queryKeys";
import { queryOptions } from "@tanstack/react-query";
import { schedulerKeys } from "@/providers/schedulerKeys";

export const batchQueryOptions = (page: number, count: number) => {
    return queryOptions({
        queryKey: [...batchKeys.lists(), page, count],
        queryFn: () => searchBatches(page, count)
    });
}

export const resultQueryOptions = (page: number, count: number) => {
    return queryOptions({
        queryKey: [...resultKeys.lists(), page, count],
        queryFn: () => searchResults(page, count)
    });
}

export const availableProgramStrategiesQueryOptions = () => {
    return queryOptions({
        queryKey: ['availableProgramStrategies'],
        queryFn: getAvailableProgramStrategies
    });
};

export const schedulerStatusQueryOptions = () => {
    return queryOptions({
        queryKey: schedulerKeys.status,
        queryFn: getSchedulerStatus
    });
};

export const resultsJsonQueryOptions = (id: number) => {
    return queryOptions({
        queryKey: ['resultsJson', id],
        queryFn: () => getResultsJson(id)
    });
};  