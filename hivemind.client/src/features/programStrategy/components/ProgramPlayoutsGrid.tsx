import { IconButton, Stack, Box } from "@mui/material";
import AddIcon from '@mui/icons-material/Add';
import Typography from '@mui/material/Typography';

import { type ProgramStrategy, type ProgramStrategyLineup} from '../types';
import { lineupSelectionTypesQueryOptions, lineupsQueryOptions} from '../api/queryOptions'
    
import EditingGrid, { type EditingGridColumns } from '@/components/EditingGrid';
import { useQuery } from "@tanstack/react-query";
import type { EnumOptionsObj } from "@/features/libraries/types";


interface ProgramPlayoutsGridProps {
    lineups: ProgramStrategyLineup[];
    update: (lineups: ProgramStrategyLineup[]) => void;
    strategy?: ProgramStrategy;
} 

const ProgramPlayoutsGrid = ({ lineups, update }: ProgramPlayoutsGridProps) => {

    const { data: selectionTypes, isLoading: lineupTypesLoading } = useQuery(lineupSelectionTypesQueryOptions());
    const { data: availableLineups, isLoading: lineupsLoading } = useQuery(lineupsQueryOptions());

    const mappedLineups = availableLineups?.reduce((acc: EnumOptionsObj, cur) => { acc[cur.id] = cur.name; return acc; }, {});

    const formatLineup = (item: number) => {
        return mappedLineups ? mappedLineups[item] : item;
    }

    const formatTypes = (item: number) => {
        return selectionTypes ? selectionTypes[item] : item;
    }

    const removeLineup = (item: ProgramStrategyLineup) => {
        const newFilterData = lineups.filter(x => x.id != item.id)
        update(newFilterData)
    }

    const addLineup = () => {
        const newFilterData = [...lineups, { id: (lineups.length + 1) * -1, lineUpId: 0, selectionType: 0, selectionOption: "" } as ProgramStrategyLineup];
        update(newFilterData);
    }

    const saveLineup = (item: ProgramStrategyLineup) => {
        update(lineups.map(lineup => lineup.id == item.id ? item : lineup));
    }

    const lineupGridColumns = [
        { name: 'lineUpId', display: 'Line Up', initialValue: 0, type: 'Select', format: formatLineup, options: availableLineups },
        { name: 'selectionType', display: 'Type', initialValue: 0, type: 'Select', format: formatTypes, options: selectionTypes },
        { name: 'selectionOption', display: 'Option', initialValue: 0, type: 'Text' }
    ] as EditingGridColumns<ProgramStrategyLineup>[]    


    return (
        <Box data-label="Playout Strategy">
            <Stack direction="row" justifyContent="space-between" sx={{ m: 1, p: 1 }}>
                    <Typography variant="h6" >Playout Strategy</Typography>
                    < IconButton onClick={addLineup} >
                        <AddIcon />
                    </IconButton>
            </Stack>
                {lineups && <EditingGrid gridItems={lineups} gridFieldColumns={lineupGridColumns} deleteItem={removeLineup} saveItem={saveLineup} isLoading={lineupTypesLoading || lineupsLoading} />}
        </Box>       
    );
};

export default ProgramPlayoutsGrid;