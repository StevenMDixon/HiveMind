import type { Query } from '../types';
import type { Media } from '../../media/types';
import type { QuerySetting, QuerySettingItem } from "../types";
import type PaginatedDataResponse from '../../../utilities/PaginatedData';


export const getQuery = async (queryId: number): Promise<Query> => {
    const response = await fetch('/api/queries/' + queryId);
    
    if (!response.ok) {
        throw new Error(`Failed to fetch query: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data;
};

export const getTestQueryResults = async (queryId: number): Promise<Media[]> => {
    const response = await fetch('/api/queries/test/' + queryId);

    if (!response.ok) {
        throw new Error(`Failed to fetch query: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.mediaItems;
};

export const getQueries = async () => {
    const response = await fetch('/api/queries');
    if (response.ok) {
        const data = await response.json();
        return data.queries;
    }

    throw new Error(`Failed to fetch queries: ${response.status} ${response.statusText}`);
};

export const createQuery = async (query: Query) => {
    const response = await fetch('/api/queries', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(query),
    });

    if (!response.ok) {
        throw new Error(`Failed to create query: ${response.status} ${response.statusText}`);
    }

    return response.json();
};

export const deleteQuery = async (queryId: number) => {
    const response = await fetch(`/api/queries/${queryId}`, {
        method: 'DELETE',
        headers: { 'Content-Type': 'application/json' }
    });

    if (!response.ok) {
        throw new Error(`Failed to delete query: ${response.status} ${response.statusText}`);
    }

    return response;
};

export const updateQuery = async(query: Query) => {
    const result = await fetch('/api/queries/' + query.id, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(query),
    });

    if (!result.ok) {
        throw new Error(`Failed to update query: ${result.status} ${result.statusText}`);
    }

    return result;
}


export const getSettings = async (): Promise<QuerySetting[]> => {
    const response = await fetch('/api/enums/querysettings');

    if (!response.ok) {
        throw new Error(`Failed to query settings: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.options;
};

export const getOptions = async (): Promise<QuerySettingItem[]> => {
    const response = await fetch('/api/enums/queryoptions');

    if (!response.ok) {
        throw new Error(`Failed to query options: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.options;
};


export const search = async (searchTerm: string, page: number, count: number): Promise<PaginatedDataResponse<Query>> => {
    let url = "/api/queries";

    url += `?search=${searchTerm}&count=${count}&page=${page}`;

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Failed to fetch media: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return {data: data.queries, dataCount: data.dataCount} as PaginatedDataResponse<Query>;
};