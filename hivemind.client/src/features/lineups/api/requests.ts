import type PaginatedDataResponse from '../../../utilities/PaginatedData';
import type { Lineup, LineupItem } from '../types';
import type { EnumOptionsObj } from '@/utilities/types';

export const getLineup = async (id: number) => {
    const response = await fetch('/api/lineups/' + id);

    if (!response.ok) {
        throw new Error(`Failed to fetch lineup: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data;
}

export const updateLineup = async (lineup: Lineup) => {
    const response = await fetch('/api/lineups/' + lineup.id, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...lineup }),
    });

    if (!response.ok) {
        throw new Error(`Failed to update lineup: ${response.status} ${response.statusText}`);
    }

    return response;
}

export const getLineups = async (): Promise<Lineup[]> => {
    const response = await fetch('/api/lineups');

    if (!response.ok) {
        throw new Error(`Failed to fetch lineups: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.lineups;
};

export const createLineup = async (lineup: Lineup) => {
    const response =  await fetch('/api/lineups', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...lineup }),
    });

    if (!response.ok) {
        throw new Error(`Failed to create lineup: ${response.status} ${response.statusText}`);
    }

    return response;
}

export const deleteLineup = async (id: number) => {
    const response = await fetch('/api/lineups/' + id, {
        method: 'DELETE',
        headers: { 'Content-Type': 'application/json' }
    });

    if (!response.ok) {
        throw new Error(`Failed to delete lineup: ${response.status} ${response.statusText}`);
    }

    return response;
}


export const createLineupItem = async(lineupItem: LineupItem) => {
    const response = await fetch('/api/lineupitems', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...lineupItem }),
    });

    if (!response.ok) {
        throw new Error(`Failed to create lineup item: ${response.status} ${response.statusText}`);
    }

    return response;
}

export const updateLineupItem = async (lineupItem: LineupItem) => {
    const response = await fetch('/api/lineupitems/' + lineupItem.id, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...lineupItem }),
    });

    if (!response.ok) {
        throw new Error(`Failed to update lineup item: ${response.status} ${response.statusText}`);
    }

    return response;
}

export const getLineupItem = async (id: number): Promise<LineupItem> => {
    const response = await fetch('/api/lineupitems/' + id);

    if (!response.ok) {
        throw new Error(`Failed to fetch lineup item: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data;
};

export const getQueryTypes = async (): Promise<EnumOptionsObj> => {
    const response = await fetch('/api/queries/types');

    if (!response.ok) {
        throw new Error(`Failed to fetch query Types: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.types;
};

export const getPlayoutTypes = async (): Promise<EnumOptionsObj> => {
    const response = await fetch('/api/enums/playout-types');

    if (!response.ok) {
        throw new Error(`Failed to fetch playout Types: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.types;
};

export const getPadToOptions = async (): Promise<EnumOptionsObj> => {
    const response = await fetch('/api/enums/padto');

    if (!response.ok) {
        throw new Error(`Failed to get pad to options: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return data.options
};


export const search = async (searchTerm: string, page: number, count: number): Promise<PaginatedDataResponse<Lineup>> => {
    let url = "/api/lineups";

    url += `?search=${searchTerm}&count=${count}&page=${page}`;

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Failed to fetch media: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    console.log(data)
    return {data: data.lineups, dataCount: data.dataCount} as PaginatedDataResponse<Lineup>;
};