import { queryOptions } from '@tanstack/react-query';
import { getProgramStrategy, getProgramStrategies, getLineupSelectionTypes, getLineups, search, getQueries, getShowsList, getRecurrenceOptions } from './requests';
import { strategyKeys } from './queryKeys';

export const programStrategyQueryOptions = () => {
    return queryOptions({
        queryKey: strategyKeys.all,
        queryFn: getProgramStrategies
    });
}

export const programStrategyDetailQueryOptions = (id: number) => {
    return queryOptions({
        queryKey: strategyKeys.detail(id),
        queryFn: () => getProgramStrategy(id)
    });
}

export const lineupSelectionTypesQueryOptions = () => {
    return queryOptions({
        queryKey: ['selectionTypes'],
        queryFn: getLineupSelectionTypes
    });
}

export const lineupsQueryOptions = () => {
    return queryOptions({
        queryKey: ['lineups'],
        queryFn: getLineups     
    });
}

export const queriesQueryOptions = () => {
    return queryOptions({
        queryKey: ['queries'],
        queryFn: getQueries     
    });
}

export const programStrategyQuerySearchOptions = (searchTerm: string, page: number, count: number) => {
    return queryOptions({
        queryKey: [...strategyKeys.all, searchTerm, page, count],
        queryFn: () => search(searchTerm, page, count)
    });
}

export const showsListQueryOptions = () => {
    return queryOptions({
        queryKey: ['showsList'],
        queryFn: getShowsList
    });
}

export const recurrenceOptionsQueryOptions = () => {
    return queryOptions({
        queryKey: [...strategyKeys.all, 'recurrenceOptions'],
        queryFn: getRecurrenceOptions
    });
}